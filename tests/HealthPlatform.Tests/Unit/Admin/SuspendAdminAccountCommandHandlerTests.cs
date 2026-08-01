using HealthPlatform.Application.Admin.Accounts;
using HealthPlatform.Application.Admin.Accounts.SuspendAdminAccount;
using HealthPlatform.Application.Auth;
using HealthPlatform.Application.Identity;
using HealthPlatform.Application.Outbox;
using HealthPlatform.Domain.Events;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.ValueObjects;
using Moq;
using Xunit;

namespace HealthPlatform.Tests.Unit.Admin;

public sealed class SuspendAdminAccountCommandHandlerTests
{
    [Fact]
    public async Task Handle_suspends_verified_doctor_and_restricts_login()
    {
        var doctor = CreateVerifiedDoctor();
        var doctorRepository = new Mock<IDoctorRepository>();
        doctorRepository.Setup(r => r.GetByIdAsync(doctor.Id, It.IsAny<CancellationToken>())).ReturnsAsync(doctor);
        doctorRepository.Setup(r => r.UpdateAsync(doctor, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var loginAccess = new Mock<IUserLoginAccessService>();
        var outbox = new Mock<IOutboxRepository>();
        var publisher = new Mock<IDomainEventPublisher>();
        var readRepository = new Mock<IAdminAccountReadRepository>();
        readRepository
            .Setup(r => r.GetAsync(AdminAccountType.Doctor, doctor.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AdminAccountSummaryReadModel(
                AdminAccountType.Doctor,
                doctor.Id,
                doctor.UserId,
                doctor.FullName,
                doctor.Email,
                doctor.PhoneNumber,
                "suspended",
                null,
                false,
                doctor.CreatedAtUtc,
                doctor.UpdatedAtUtc));

        var handler = new SuspendAdminAccountCommandHandler(
            doctorRepository.Object,
            Mock.Of<IPharmacyRepository>(),
            Mock.Of<ILabPartnerRepository>(),
            loginAccess.Object,
            outbox.Object,
            publisher.Object,
            readRepository.Object);

        var result = await handler.Handle(
            new SuspendAdminAccountCommand(AdminAccountType.Doctor, doctor.Id),
            CancellationToken.None);

        Assert.Equal("suspended", result.Status);
        Assert.Equal(DoctorVerificationStatus.Suspended, doctor.VerificationStatus);
        loginAccess.Verify(s => s.RestrictLoginAsync(doctor.UserId, It.IsAny<CancellationToken>()), Times.Once);
        outbox.Verify(o => o.EnqueueAsync(It.IsAny<IDomainEvent>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_suspends_verified_pharmacy_and_restricts_login()
    {
        var pharmacy = CreateVerifiedPharmacy();
        var pharmacyRepository = new Mock<IPharmacyRepository>();
        pharmacyRepository.Setup(r => r.GetByIdAsync(pharmacy.Id, It.IsAny<CancellationToken>())).ReturnsAsync(pharmacy);
        pharmacyRepository.Setup(r => r.UpdateAsync(pharmacy, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var loginAccess = new Mock<IUserLoginAccessService>();
        var readRepository = new Mock<IAdminAccountReadRepository>();
        readRepository
            .Setup(r => r.GetAsync(AdminAccountType.Pharmacy, pharmacy.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AdminAccountSummaryReadModel(
                AdminAccountType.Pharmacy,
                pharmacy.Id,
                pharmacy.UserId,
                pharmacy.Name,
                pharmacy.ContactEmail,
                pharmacy.ContactPhone,
                "suspended",
                null,
                false,
                pharmacy.CreatedAtUtc,
                pharmacy.UpdatedAtUtc));

        var handler = new SuspendAdminAccountCommandHandler(
            Mock.Of<IDoctorRepository>(),
            pharmacyRepository.Object,
            Mock.Of<ILabPartnerRepository>(),
            loginAccess.Object,
            Mock.Of<IOutboxRepository>(),
            Mock.Of<IDomainEventPublisher>(),
            readRepository.Object);

        var result = await handler.Handle(
            new SuspendAdminAccountCommand(AdminAccountType.Pharmacy, pharmacy.Id),
            CancellationToken.None);

        Assert.Equal("suspended", result.Status);
        Assert.Equal(PharmacyVerificationStatus.Suspended, pharmacy.VerificationStatus);
        loginAccess.Verify(s => s.RestrictLoginAsync(pharmacy.UserId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_suspends_verified_lab_partner_and_restricts_login()
    {
        var labPartner = CreateVerifiedLabPartner();
        var labPartnerRepository = new Mock<ILabPartnerRepository>();
        labPartnerRepository
            .Setup(r => r.GetByIdAsync(labPartner.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(labPartner);
        labPartnerRepository
            .Setup(r => r.UpdateAsync(labPartner, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var loginAccess = new Mock<IUserLoginAccessService>();
        var readRepository = new Mock<IAdminAccountReadRepository>();
        readRepository
            .Setup(r => r.GetAsync(AdminAccountType.LabPartner, labPartner.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AdminAccountSummaryReadModel(
                AdminAccountType.LabPartner,
                labPartner.Id,
                labPartner.UserId,
                labPartner.Name,
                labPartner.ContactEmail,
                labPartner.ContactPhone,
                "suspended",
                null,
                false,
                labPartner.CreatedAtUtc,
                labPartner.UpdatedAtUtc));

        var handler = new SuspendAdminAccountCommandHandler(
            Mock.Of<IDoctorRepository>(),
            Mock.Of<IPharmacyRepository>(),
            labPartnerRepository.Object,
            loginAccess.Object,
            Mock.Of<IOutboxRepository>(),
            Mock.Of<IDomainEventPublisher>(),
            readRepository.Object);

        var result = await handler.Handle(
            new SuspendAdminAccountCommand(AdminAccountType.LabPartner, labPartner.Id),
            CancellationToken.None);

        Assert.Equal("suspended", result.Status);
        Assert.Equal(LabPartnerVerificationStatus.Suspended, labPartner.VerificationStatus);
        loginAccess.Verify(s => s.RestrictLoginAsync(labPartner.UserId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_rejects_suspending_rejected_doctor()
    {
        var doctor = CreatePendingDoctor();
        doctor.RejectLicense("bad license");
        doctor.ClearDomainEvents();

        var doctorRepository = new Mock<IDoctorRepository>();
        doctorRepository.Setup(r => r.GetByIdAsync(doctor.Id, It.IsAny<CancellationToken>())).ReturnsAsync(doctor);

        var handler = new SuspendAdminAccountCommandHandler(
            doctorRepository.Object,
            Mock.Of<IPharmacyRepository>(),
            Mock.Of<ILabPartnerRepository>(),
            Mock.Of<IUserLoginAccessService>(),
            Mock.Of<IOutboxRepository>(),
            Mock.Of<IDomainEventPublisher>(),
            Mock.Of<IAdminAccountReadRepository>());

        var ex = await Assert.ThrowsAsync<Application.Exceptions.DomainException>(() =>
            handler.Handle(
                new SuspendAdminAccountCommand(AdminAccountType.Doctor, doctor.Id),
                CancellationToken.None));

        Assert.Equal(AdminAccountErrorCodes.InvalidAccountState, ex.Code);
    }

    private static Doctor CreateVerifiedDoctor()
    {
        var doctor = CreatePendingDoctor();
        doctor.VerifyLicense();
        doctor.ClearDomainEvents();
        return doctor;
    }

    private static Doctor CreatePendingDoctor()
    {
        var doctorId = Guid.CreateVersion7();
        return Doctor.Register(
            doctorId,
            Guid.CreateVersion7(),
            "Dr. Test",
            $"HPCZ-{Guid.NewGuid():N}"[..20],
            "General Practice",
            5,
            "12 Samora Machel Ave",
            new GeoPoint(-17.8252, 31.0335),
            25m,
            40m,
            null,
            $"doctor-{Guid.NewGuid():N}@example.com",
            $"+2637{Random.Shared.Next(10_000_000, 99_999_999)}",
            null,
            null,
            [
                DoctorAvailabilitySlot.Create(
                    doctorId,
                    DayOfWeek.Monday,
                    new TimeOnly(8, 0),
                    new TimeOnly(12, 0),
                    30,
                    DoctorAppointmentType.Both)
            ]);
    }

    private static Pharmacy CreateVerifiedPharmacy()
    {
        var pharmacy = Pharmacy.Register(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            "Central Pharmacy",
            "1 Main Street, Harare",
            new GeoPoint(-17.8, 31.0),
            $"pharmacy-{Guid.NewGuid():N}@example.com",
            $"+2637{Random.Shared.Next(10_000_000, 99_999_999)}",
            null);
        pharmacy.Approve();
        pharmacy.ClearDomainEvents();
        return pharmacy;
    }

    private static LabPartner CreateVerifiedLabPartner()
    {
        var labPartner = LabPartner.Register(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            "Harare Diagnostics",
            $"LAB-{Guid.NewGuid():N}"[..12],
            "1 Lab Street, Harare",
            new GeoPoint(-17.81, 31.02),
            $"lab-{Guid.NewGuid():N}@example.com",
            $"+2637{Random.Shared.Next(10_000_000, 99_999_999)}");
        labPartner.Approve();
        labPartner.ClearDomainEvents();
        return labPartner;
    }
}
