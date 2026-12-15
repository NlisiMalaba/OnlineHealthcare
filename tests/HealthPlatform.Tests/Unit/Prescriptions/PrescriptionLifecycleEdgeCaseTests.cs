using FluentValidation.TestHelper;
using HealthPlatform.Application.Identity.RegisterPatient;
using HealthPlatform.Application.Identity.VerifyDoctorLicense;
using HealthPlatform.Application.Prescriptions.CancelPrescription;
using HealthPlatform.Application.Prescriptions.CreatePrescription;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Infrastructure.Prescriptions;
using HealthPlatform.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Unit.Prescriptions;

public sealed class PrescriptionLifecycleEdgeCaseTests : IAsyncLifetime
{
    private FakeTimeProvider _timeProvider = null!;
    private PatientRegistrationTestHost _host = null!;

    public Task InitializeAsync()
    {
        _timeProvider = new FakeTimeProvider(new DateTime(2026, 6, 24, 10, 0, 0, DateTimeKind.Utc));
        _host = new PatientRegistrationTestHost(timeProvider: _timeProvider);
        return Task.CompletedTask;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task Cancel_rejects_whitespace_only_reason()
    {
        var validator = new CancelPrescriptionCommandValidator();
        var result = validator.TestValidate(new CancelPrescriptionCommand(Guid.CreateVersion7(), "   "));
        result.ShouldHaveValidationErrorFor(x => x.Reason);
    }

    [Fact]
    public void Drug_interaction_checker_returns_empty_for_empty_active_schedule()
    {
        var checker = new StaticDrugInteractionChecker();
        var alerts = checker.Check("Ibuprofen", []);
        Assert.Empty(alerts);
    }

    [Fact]
    public async Task Create_prescription_with_empty_schedule_writes_no_interaction_outbox_events()
    {
        var doctor = await SeedVerifiedDoctorAsync();
        var patient = await SeedPatientAsync();

        _host.CurrentUser.UserId = doctor.UserId;
        await _host.Sender.Send(
            new CreatePrescriptionCommand(
                patient.Id,
                "Ibuprofen",
                "400mg",
                "Every 8 hours",
                5,
                null,
                null,
                null),
            CancellationToken.None);

        Assert.False(await _host.DbContext.DomainEventOutbox
            .AnyAsync(x => x.EventType.Contains("DrugInteractionAlertDetectedDomainEvent")));
    }

    private async Task<Doctor> SeedVerifiedDoctorAsync()
    {
        var registration = await _host.Sender.Send(
            DoctorRegistrationTestData.CreateValidCommand(),
            CancellationToken.None);
        await _host.Sender.Send(new VerifyDoctorLicenseCommand(registration.DoctorId), CancellationToken.None);
        return await _host.DbContext.Doctors.SingleAsync(d => d.Id == registration.DoctorId);
    }

    private async Task<Patient> SeedPatientAsync()
    {
        await _host.Sender.Send(
            new RegisterPatientCommand(
                PatientAuthProvider.Email,
                "Edge Case Patient",
                null,
                $"patient-edge-{Guid.NewGuid():N}@example.com",
                PatientRegistrationTestHost.ValidPassword,
                null),
            CancellationToken.None);

        return await _host.DbContext.Patients.OrderByDescending(p => p.CreatedAtUtc).FirstAsync();
    }
}
