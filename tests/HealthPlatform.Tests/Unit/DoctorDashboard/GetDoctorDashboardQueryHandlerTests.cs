using HealthPlatform.Application.DoctorDashboard;
using HealthPlatform.Application.DoctorDashboard.GetDoctorDashboard;
using HealthPlatform.Application.Identity;
using HealthPlatform.Domain.Appointments;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.ValueObjects;
using HealthPlatform.Tests.Support;
using Moq;
using Xunit;

namespace HealthPlatform.Tests.Unit.DoctorDashboard;

public sealed class GetDoctorDashboardQueryHandlerTests
{
    [Fact]
    public async Task Handle_returns_cached_dashboard_without_hitting_repository()
    {
        var doctor = CreateDoctor();
        var cached = CreateDashboard(generatedAtUtc: new DateTime(2026, 8, 1, 12, 0, 0, DateTimeKind.Utc));
        var currentUser = new Mock<ICurrentUserAccessor>();
        currentUser.SetupGet(c => c.UserId).Returns(doctor.UserId);

        var doctorRepository = new Mock<IDoctorRepository>();
        doctorRepository
            .Setup(r => r.GetByUserIdWithSlotsAsync(doctor.UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        var cache = new Mock<IDoctorDashboardCache>();
        cache.Setup(c => c.GetAsync(doctor.Id, It.IsAny<CancellationToken>())).ReturnsAsync(cached);

        var repository = new Mock<IDoctorDashboardRepository>();
        var timeProvider = new FakeTimeProvider(new DateTime(2026, 8, 1, 12, 30, 0, DateTimeKind.Utc));
        var handler = new GetDoctorDashboardQueryHandler(
            currentUser.Object,
            doctorRepository.Object,
            repository.Object,
            cache.Object,
            timeProvider);

        var result = await handler.Handle(new GetDoctorDashboardQuery(), CancellationToken.None);

        Assert.Same(cached, result);
        repository.Verify(
            r => r.GetDashboardAsync(It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()),
            Times.Never);
        cache.Verify(
            c => c.SetAsync(It.IsAny<Guid>(), It.IsAny<DoctorDashboardDto>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_loads_maps_and_caches_dashboard_on_cache_miss()
    {
        var doctor = CreateDoctor();
        var asOfUtc = new DateTime(2026, 8, 1, 10, 0, 0, DateTimeKind.Utc);
        var patientId = Guid.CreateVersion7();
        var appointmentId = Guid.CreateVersion7();
        var prescriptionId = Guid.CreateVersion7();

        var currentUser = new Mock<ICurrentUserAccessor>();
        currentUser.SetupGet(c => c.UserId).Returns(doctor.UserId);

        var doctorRepository = new Mock<IDoctorRepository>();
        doctorRepository
            .Setup(r => r.GetByUserIdWithSlotsAsync(doctor.UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        var cache = new Mock<IDoctorDashboardCache>();
        cache.Setup(c => c.GetAsync(doctor.Id, It.IsAny<CancellationToken>())).ReturnsAsync((DoctorDashboardDto?)null);

        var repository = new Mock<IDoctorDashboardRepository>();
        repository
            .Setup(r => r.GetDashboardAsync(doctor.Id, asOfUtc, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new DoctorDashboardReadModel(
                [
                    new DoctorUpcomingAppointmentReadModel(
                        appointmentId,
                        patientId,
                        "Ada Patient",
                        asOfUtc.AddHours(2),
                        ConsultationType.General,
                        AppointmentStatus.Confirmed)
                ],
                [],
                [
                    new DoctorPendingPrescriptionReadModel(
                        prescriptionId,
                        patientId,
                        "Ada Patient",
                        "Amoxicillin",
                        "500mg",
                        "Twice daily",
                        asOfUtc.AddDays(-1),
                        asOfUtc.AddDays(29))
                ],
                [new DoctorPatientListItemReadModel(patientId, "Ada Patient", null)],
                [
                    new DoctorActivePrescriptionReadModel(
                        prescriptionId,
                        patientId,
                        "Amoxicillin",
                        asOfUtc.AddDays(29))
                ]));

        DoctorDashboardDto? cachedValue = null;
        cache
            .Setup(c => c.SetAsync(doctor.Id, It.IsAny<DoctorDashboardDto>(), It.IsAny<CancellationToken>()))
            .Callback<Guid, DoctorDashboardDto, CancellationToken>((_, dto, _) => cachedValue = dto)
            .Returns(Task.CompletedTask);

        var handler = new GetDoctorDashboardQueryHandler(
            currentUser.Object,
            doctorRepository.Object,
            repository.Object,
            cache.Object,
            new FakeTimeProvider(asOfUtc));

        var result = await handler.Handle(new GetDoctorDashboardQuery(), CancellationToken.None);

        Assert.Single(result.UpcomingAppointments);
        Assert.Equal(appointmentId, result.UpcomingAppointments[0].AppointmentId);
        Assert.Equal("confirmed", result.UpcomingAppointments[0].Status);
        Assert.Single(result.PendingPrescriptions);
        Assert.Equal("Amoxicillin", result.PendingPrescriptions[0].MedicationName);
        Assert.Single(result.Patients);
        Assert.Equal("Ada Patient", result.Patients[0].PatientName);
        Assert.Single(result.Patients[0].ActivePrescriptions);
        Assert.Equal(asOfUtc, result.GeneratedAtUtc);
        Assert.Equal(asOfUtc.AddMinutes(DoctorDashboardPolicies.MaxStalenessMinutes), result.FreshUntilUtc);
        Assert.NotNull(cachedValue);
        Assert.Equal(result.GeneratedAtUtc, cachedValue!.GeneratedAtUtc);
    }

    private static Doctor CreateDoctor()
    {
        var doctorId = Guid.CreateVersion7();
        return Doctor.Register(
            doctorId,
            Guid.CreateVersion7(),
            "Dr. Dashboard",
            $"LIC-{Guid.CreateVersion7():N}"[..12],
            "General Practice",
            8,
            "1 First St",
            new GeoPoint(-17.8, 31.0),
            50m,
            40m,
            null,
            $"doc-{Guid.CreateVersion7():N}@example.com",
            $"+26377{Random.Shared.Next(1000000, 9999999)}",
            null,
            null,
            [DoctorAvailabilitySlot.Create(
                doctorId,
                DayOfWeek.Monday,
                new TimeOnly(9, 0),
                new TimeOnly(12, 0),
                30,
                DoctorAppointmentType.Both)]);
    }

    private static DoctorDashboardDto CreateDashboard(DateTime generatedAtUtc) =>
        new([], [], [], [], generatedAtUtc, generatedAtUtc.Add(DoctorDashboardPolicies.CacheTtl));
}
