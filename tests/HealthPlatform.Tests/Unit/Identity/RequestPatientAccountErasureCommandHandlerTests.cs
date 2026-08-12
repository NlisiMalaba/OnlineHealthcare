using HealthPlatform.Application.Appointments;
using HealthPlatform.Application.Audit;
using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Identity;
using HealthPlatform.Application.Identity.Erasure;
using HealthPlatform.Application.Identity.RegisterPatient;
using HealthPlatform.Application.Identity.RequestPatientAccountErasure;
using HealthPlatform.Application.NextOfKin;
using HealthPlatform.Application.Payments;
using HealthPlatform.Domain.Appointments;
using HealthPlatform.Domain.Audit;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.NextOfKin;
using HealthPlatform.Domain.Payments;
using HealthPlatform.Infrastructure.Identity;
using HealthPlatform.Tests.Support;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Unit.Identity;

public sealed class RequestPatientAccountErasureCommandHandlerTests : IAsyncLifetime
{
    private PatientRegistrationTestHost _host = null!;

    public async Task InitializeAsync()
    {
        _host = new PatientRegistrationTestHost();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task Handle_soft_deletes_anonymizes_pii_restricts_login_and_writes_audit()
    {
        var registration = await RegisterPatientAsync("Erase Me", $"erase-{Guid.NewGuid():N}@example.com");
        var patientBefore = await _host.DbContext.Patients.SingleAsync(p => p.Id == registration.PatientId);
        _host.CurrentUser.UserId = patientBefore.UserId;

        var contact = NextOfKinContact.Create(
            patientBefore.Id,
            "Kin Name",
            "Spouse",
            "+263771111111",
            "kin@example.com",
            isMentalHealthContact: false);
        await _host.GetRequiredService<INextOfKinRepository>().AddAsync(contact, CancellationToken.None);
        await _host.DbContext.SaveChangesAsync();

        var result = await _host.Sender.Send(new RequestPatientAccountErasureCommand(), CancellationToken.None);

        Assert.Equal(registration.PatientId, result.PatientId);
        Assert.Equal("erased", result.Status);

        var erased = await _host.DbContext.Patients
            .IgnoreQueryFilters()
            .SingleAsync(p => p.Id == registration.PatientId);
        Assert.True(erased.IsDeleted);
        Assert.NotNull(erased.DeletedAt);
        Assert.Equal(Patient.AnonymizedFullName, erased.FullName);
        Assert.Null(erased.Email);
        Assert.Null(erased.PhoneNumber);
        Assert.Null(erased.DateOfBirth);
        Assert.Empty(erased.KnownAllergies);
        Assert.Empty(erased.ChronicConditions);

        var visible = await _host.DbContext.Patients
            .SingleOrDefaultAsync(p => p.Id == registration.PatientId);
        Assert.Null(visible);

        var userManager = _host.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await userManager.FindByIdAsync(patientBefore.UserId.ToString());
        Assert.NotNull(user);
        Assert.Equal($"erased-{registration.PatientId:N}@erased.invalid", user.Email);
        Assert.True(await userManager.IsLockedOutAsync(user));

        var anonymizedContact = await _host.DbContext.Set<NextOfKinContact>()
            .SingleAsync(c => c.Id == contact.Id);
        Assert.Equal("Deleted Contact", anonymizedContact.FullName);
        Assert.Equal("erased", anonymizedContact.PhoneNumber);
        Assert.Null(anonymizedContact.Email);

        var audit = await _host.DbContext.AuditLogs.SingleAsync(
            log => log.Action == AuditActions.PatientAccountErasureRequested);
        Assert.Equal(registration.PatientId, audit.ActorId);
        Assert.Equal(AuditActorType.Patient, audit.ActorType);
        Assert.Equal("patient", audit.ResourceType);
    }

    [Fact]
    public async Task Handle_blocks_when_failed_payment_still_in_retention_window()
    {
        var registration = await RegisterPatientAsync("Hold Me", $"hold-{Guid.NewGuid():N}@example.com");
        var patient = await _host.DbContext.Patients.SingleAsync(p => p.Id == registration.PatientId);
        _host.CurrentUser.UserId = patient.UserId;

        var payment = Payment.RecordFailure(
            patient.Id,
            amountMinorUnits: 1000,
            currency: "USD",
            PaymentMethod.Card,
            PaymentGatewayType.Flutterwave,
            gatewayReference: null,
            appointmentId: null,
            medicationOrderId: null,
            labOrderId: null,
            failureCode: "CARD_DECLINED",
            failureMessage: "Card declined",
            failedAtUtc: DateTime.UtcNow,
            retentionExpiresAtUtc: DateTime.UtcNow.AddMinutes(10));
        await _host.GetRequiredService<IPaymentRepository>().AddAsync(payment, CancellationToken.None);
        await _host.GetRequiredService<IPaymentRepository>().SaveChangesAsync(CancellationToken.None);

        var ex = await Assert.ThrowsAsync<DomainException>(() =>
            _host.Sender.Send(new RequestPatientAccountErasureCommand(), CancellationToken.None));

        Assert.Equal(IdentityErrorCodes.PatientErasureBlockedByRetention, ex.Code);
        Assert.Contains("pending_payments", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Handle_blocks_when_future_confirmed_appointment_exists()
    {
        var registration = await RegisterPatientAsync("Booked", $"booked-{Guid.NewGuid():N}@example.com");
        var patient = await _host.DbContext.Patients.SingleAsync(p => p.Id == registration.PatientId);
        _host.CurrentUser.UserId = patient.UserId;

        var appointment = Appointment.CreatePendingPayment(
            patient.Id,
            doctorId: Guid.CreateVersion7(),
            slotId: Guid.CreateVersion7(),
            ConsultationType.General,
            scheduledAtUtc: DateTime.UtcNow.AddDays(2),
            slotHoldExpiresAtUtc: DateTime.UtcNow.AddMinutes(10));
        appointment.ConfirmOnPayment(DateTime.UtcNow);
        await _host.GetRequiredService<IAppointmentRepository>().AddAsync(appointment, CancellationToken.None);
        await _host.DbContext.SaveChangesAsync();

        var ex = await Assert.ThrowsAsync<DomainException>(() =>
            _host.Sender.Send(new RequestPatientAccountErasureCommand(), CancellationToken.None));

        Assert.Equal(IdentityErrorCodes.PatientErasureBlockedByRetention, ex.Code);
        Assert.Contains("future_appointments", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Handle_second_erasure_returns_not_found_due_to_soft_delete_filter()
    {
        var registration = await RegisterPatientAsync("Twice", $"twice-{Guid.NewGuid():N}@example.com");
        var patient = await _host.DbContext.Patients.SingleAsync(p => p.Id == registration.PatientId);
        _host.CurrentUser.UserId = patient.UserId;

        await _host.Sender.Send(new RequestPatientAccountErasureCommand(), CancellationToken.None);

        var ex = await Assert.ThrowsAsync<NotFoundException>(() =>
            _host.Sender.Send(new RequestPatientAccountErasureCommand(), CancellationToken.None));

        Assert.Equal(IdentityErrorCodes.PatientNotFound, ex.Code);
    }

    private async Task<PatientRegistrationResponseDto> RegisterPatientAsync(string fullName, string email) =>
        await _host.Sender.Send(
            new RegisterPatientCommand(
                PatientAuthProvider.Email,
                fullName,
                null,
                email,
                PatientRegistrationTestHost.ValidPassword,
                null),
            CancellationToken.None);
}

public sealed class PatientErasureRetentionEvaluatorTests
{
    [Fact]
    public async Task Evaluate_allows_when_no_holds()
    {
        await using var host = new PatientRegistrationTestHost();
        var evaluator = host.GetRequiredService<IPatientErasureRetentionEvaluator>();

        var result = await evaluator.EvaluateAsync(Guid.CreateVersion7(), CancellationToken.None);

        Assert.True(result.CanErase);
        Assert.Empty(result.BlockingReasons);
    }
}

public sealed class PatientRequestErasureDomainTests
{
    [Fact]
    public void RequestErasure_anonymizes_and_raises_domain_event()
    {
        var patient = Patient.RegisterWithEmail(Guid.CreateVersion7(), "Ada Lovelace", "ada@example.com");
        patient.ClearDomainEvents();
        patient.UpdateProfile(
            null,
            new DateOnly(1990, 1, 1),
            BloodType.OPositive,
            ["penicillin"],
            ["asthma"],
            "patients/photo.jpg");

        var erasedAt = DateTime.UtcNow;
        patient.RequestErasure(erasedAt);

        Assert.True(patient.IsDeleted);
        Assert.Equal(erasedAt, patient.DeletedAt);
        Assert.Equal(Patient.AnonymizedFullName, patient.FullName);
        Assert.Null(patient.Email);
        Assert.Null(patient.ProfilePhotoStorageKey);
        Assert.Empty(patient.KnownAllergies);
        Assert.Contains(
            patient.DomainEvents,
            e => e is HealthPlatform.Domain.Identity.Events.PatientAccountErasureRequestedDomainEvent);
    }

    [Fact]
    public void RequestErasure_when_already_deleted_throws()
    {
        var patient = Patient.RegisterWithPhone(Guid.CreateVersion7(), "Already Gone", "+263770000001");
        patient.ClearDomainEvents();
        patient.RequestErasure(DateTime.UtcNow);

        Assert.Throws<AccountAlreadyDeactivatedException>(() =>
            patient.RequestErasure(DateTime.UtcNow));
    }
}
