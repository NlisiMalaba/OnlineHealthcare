using FluentValidation.TestHelper;
using HealthPlatform.Application.Analytics;
using HealthPlatform.Application.DoctorDashboard;
using HealthPlatform.Application.DoctorDashboard.GetDoctorPatientAnalytics;
using HealthPlatform.Application.Identity;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.ValueObjects;
using HealthPlatform.Tests.Support;
using Moq;
using Xunit;

namespace HealthPlatform.Tests.Unit.DoctorDashboard;

public sealed class GetDoctorPatientAnalyticsQueryHandlerTests
{
    [Fact]
    public async Task Handle_maps_active_patients_new_patients_and_consultation_frequency()
    {
        var doctor = CreateDoctor();
        var from = new DateOnly(2026, 7, 1);
        var to = new DateOnly(2026, 7, 31);

        var currentUser = new Mock<ICurrentUserAccessor>();
        currentUser.SetupGet(c => c.UserId).Returns(doctor.UserId);

        var doctorRepository = new Mock<IDoctorRepository>();
        doctorRepository
            .Setup(r => r.GetByUserIdWithSlotsAsync(doctor.UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        var expected = new DoctorPatientAnalyticsDto(
            from,
            to,
            TotalActivePatients: 5,
            NewPatientsByPeriod:
            [
                new DoctorNewPatientsByPeriodDto(new DateOnly(2026, 7, 10), 2),
                new DoctorNewPatientsByPeriodDto(new DateOnly(2026, 7, 12), 1)
            ],
            ConsultationFrequency:
            [
                new DoctorConsultationFrequencyDto(new DateOnly(2026, 7, 11), 3),
                new DoctorConsultationFrequencyDto(new DateOnly(2026, 7, 15), 1)
            ]);

        var analyticsClient = new Mock<IAnalyticsClient>();
        analyticsClient
            .Setup(c => c.GetDoctorPatientsAsync(
                doctor.Id,
                from,
                to,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        var handler = new GetDoctorPatientAnalyticsQueryHandler(
            currentUser.Object,
            doctorRepository.Object,
            analyticsClient.Object,
            new FakeTimeProvider(new DateTime(2026, 8, 1, 12, 0, 0, DateTimeKind.Utc)));

        var result = await handler.Handle(
            new GetDoctorPatientAnalyticsQuery(from, to),
            CancellationToken.None);

        Assert.Equal(from, result.From);
        Assert.Equal(to, result.To);
        Assert.Equal(5, result.TotalActivePatients);
        Assert.Equal(2, result.NewPatientsByPeriod.Count);
        Assert.Equal(2, result.NewPatientsByPeriod[0].NewPatientCount);
        Assert.Equal(2, result.ConsultationFrequency.Count);
        Assert.Equal(3, result.ConsultationFrequency[0].ConsultationCount);
    }

    [Fact]
    public async Task Handle_defaults_range_to_last_thirty_days_ending_today_utc()
    {
        var doctor = CreateDoctor();
        var today = new DateOnly(2026, 8, 1);
        var expectedFrom = today.AddDays(-(DoctorDashboardPolicies.DefaultAnalyticsRangeDays - 1));

        var currentUser = new Mock<ICurrentUserAccessor>();
        currentUser.SetupGet(c => c.UserId).Returns(doctor.UserId);

        var doctorRepository = new Mock<IDoctorRepository>();
        doctorRepository
            .Setup(r => r.GetByUserIdWithSlotsAsync(doctor.UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        DateOnly? capturedFrom = null;
        DateOnly? capturedTo = null;
        var analyticsClient = new Mock<IAnalyticsClient>();
        analyticsClient
            .Setup(c => c.GetDoctorPatientsAsync(
                doctor.Id,
                It.IsAny<DateOnly>(),
                It.IsAny<DateOnly>(),
                It.IsAny<CancellationToken>()))
            .Callback<Guid, DateOnly, DateOnly, CancellationToken>((_, from, to, _) =>
            {
                capturedFrom = from;
                capturedTo = to;
            })
            .ReturnsAsync(new DoctorPatientAnalyticsDto(expectedFrom, today, 0, [], []));

        var handler = new GetDoctorPatientAnalyticsQueryHandler(
            currentUser.Object,
            doctorRepository.Object,
            analyticsClient.Object,
            new FakeTimeProvider(new DateTime(2026, 8, 1, 15, 0, 0, DateTimeKind.Utc)));

        var result = await handler.Handle(new GetDoctorPatientAnalyticsQuery(), CancellationToken.None);

        Assert.Equal(expectedFrom, result.From);
        Assert.Equal(today, result.To);
        Assert.Equal(expectedFrom, capturedFrom);
        Assert.Equal(today, capturedTo);
    }

    private static Doctor CreateDoctor()
    {
        var doctorId = Guid.CreateVersion7();
        return Doctor.Register(
            doctorId,
            Guid.CreateVersion7(),
            "Dr. Patients",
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
}

public sealed class GetDoctorPatientAnalyticsQueryValidatorTests
{
    private readonly GetDoctorPatientAnalyticsQueryValidator _validator = new();

    [Fact]
    public void Validate_accepts_valid_range()
    {
        var result = _validator.TestValidate(
            new GetDoctorPatientAnalyticsQuery(new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31)));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_rejects_from_after_to()
    {
        var result = _validator.TestValidate(
            new GetDoctorPatientAnalyticsQuery(new DateOnly(2026, 8, 1), new DateOnly(2026, 7, 1)));

        result.ShouldHaveValidationErrorFor(x => x);
    }

    [Fact]
    public void Validate_rejects_range_exceeding_max_days()
    {
        var from = new DateOnly(2026, 1, 1);
        var to = from.AddDays(DoctorDashboardPolicies.MaxAnalyticsRangeDays);

        var result = _validator.TestValidate(new GetDoctorPatientAnalyticsQuery(from, to));

        result.ShouldHaveValidationErrorFor(x => x);
    }
}
