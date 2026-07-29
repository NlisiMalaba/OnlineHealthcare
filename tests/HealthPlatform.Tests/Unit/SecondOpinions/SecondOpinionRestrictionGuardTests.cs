using HealthPlatform.Application.Audit;
using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.HealthRecords;
using HealthPlatform.Application.HealthRecords.CreateHealthRecordEntry;
using HealthPlatform.Application.Identity.RegisterPatient;
using HealthPlatform.Application.Identity.VerifyDoctorLicense;
using HealthPlatform.Application.Prescriptions.CreatePrescription;
using HealthPlatform.Application.SecondOpinions;
using HealthPlatform.Application.SecondOpinions.RequestSecondOpinion;
using HealthPlatform.Domain.HealthRecords;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Unit.SecondOpinions;

public sealed class SecondOpinionRestrictionGuardTests : IAsyncLifetime
{
    private PatientRegistrationTestHost _host = null!;

    public async Task InitializeAsync()
    {
        _host = new PatientRegistrationTestHost();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task Second_opinion_doctor_cannot_issue_prescription_and_violation_is_audited()
    {
        var (consultingDoctor, patient, _) = await SeedPendingSecondOpinionAsync();
        _host.CurrentUser.UserId = consultingDoctor.UserId;

        var ex = await Assert.ThrowsAsync<AccessDeniedException>(() => _host.Sender.Send(
            new CreatePrescriptionCommand(
                patient.Id,
                "Amoxicillin",
                "500mg",
                "Twice daily",
                7,
                null,
                null,
                null),
            CancellationToken.None));

        Assert.Equal("SECOND_OPINION_RESTRICTED", ex.Code);

        var auditLog = await _host.DbContext.AuditLogs.SingleAsync(
            x => x.Action == AuditActions.SecondOpinionRestrictionViolation);
        Assert.Equal(consultingDoctor.Id, auditLog.ActorId);
        Assert.Equal("second_opinion", auditLog.ResourceType);
    }

    [Fact]
    public async Task Second_opinion_doctor_cannot_create_health_record_entry()
    {
        var (consultingDoctor, patient, _) = await SeedPendingSecondOpinionAsync();
        var healthRecord = await _host.DbContext.HealthRecords.SingleAsync(x => x.PatientId == patient.Id);
        _host.CurrentUser.UserId = consultingDoctor.UserId;

        var ex = await Assert.ThrowsAsync<AccessDeniedException>(() => _host.Sender.Send(
            new CreateHealthRecordEntryCommand(
                healthRecord.Id,
                HealthRecordEntryType.ConsultationNote,
                new HealthRecordEntryContentPayload(ConsultationNote: new ConsultationNoteContent("Unauthorized note", null)),
                true),
            CancellationToken.None));

        Assert.Equal("SECOND_OPINION_RESTRICTED", ex.Code);
    }

    [Fact]
    public async Task Second_opinion_doctor_guard_blocks_primary_treating_doctor_operation()
    {
        var (consultingDoctor, patient, secondOpinionId) = await SeedPendingSecondOpinionAsync();

        var guard = _host.GetRequiredService<ISecondOpinionRestrictionGuard>();

        var ex = await Assert.ThrowsAsync<AccessDeniedException>(() => guard.EnsureDoctorNotRestrictedAsync(
            consultingDoctor.Id,
            patient.Id,
            SecondOpinionRestrictionOperations.AssignCarePlan,
            CancellationToken.None));

        Assert.Equal("SECOND_OPINION_RESTRICTED", ex.Code);

        var auditLog = await _host.DbContext.AuditLogs.SingleAsync(
            x => x.Action == AuditActions.SecondOpinionRestrictionViolation
                && x.ResourceId == secondOpinionId);
        Assert.Equal(consultingDoctor.Id, auditLog.ActorId);
    }

    [Fact]
    public async Task Unrestricted_doctor_can_still_issue_prescription_for_same_patient()
    {
        var (_, patient, _) = await SeedPendingSecondOpinionAsync();
        var treatingDoctor = await SeedVerifiedDoctorAsync("treating");
        _host.CurrentUser.UserId = treatingDoctor.UserId;

        var result = await _host.Sender.Send(
            new CreatePrescriptionCommand(
                patient.Id,
                "Lisinopril",
                "10mg",
                "Once daily",
                30,
                null,
                null,
                null),
            CancellationToken.None);

        Assert.Equal(treatingDoctor.Id, result.DoctorId);
        Assert.Equal(patient.Id, result.PatientId);
    }

    private async Task<(Doctor ConsultingDoctor, Patient Patient, Guid SecondOpinionId)> SeedPendingSecondOpinionAsync()
    {
        var patient = await SeedPatientAsync();
        var consultingDoctor = await SeedVerifiedDoctorAsync("consulting");
        _host.CurrentUser.UserId = patient.UserId;

        var result = await _host.Sender.Send(
            new RequestSecondOpinionCommand(
                consultingDoctor.Id,
                ["diagnoses", "medications"]),
            CancellationToken.None);

        return (consultingDoctor, patient, result.Id);
    }

    private async Task<Doctor> SeedVerifiedDoctorAsync(string suffix)
    {
        var registration = await _host.Sender.Send(
            DoctorRegistrationTestData.CreateValidCommand($"doctor-{suffix}-{Guid.NewGuid():N}@example.com"),
            CancellationToken.None);
        await _host.Sender.Send(new VerifyDoctorLicenseCommand(registration.DoctorId), CancellationToken.None);
        return await _host.DbContext.Doctors.SingleAsync(d => d.Id == registration.DoctorId);
    }

    private async Task<Patient> SeedPatientAsync()
    {
        await _host.Sender.Send(
            new RegisterPatientCommand(
                PatientAuthProvider.Email,
                "Restriction Patient",
                null,
                $"restriction-{Guid.NewGuid():N}@example.com",
                PatientRegistrationTestHost.ValidPassword,
                null),
            CancellationToken.None);

        return await _host.DbContext.Patients
            .OrderByDescending(p => p.CreatedAtUtc)
            .FirstAsync();
    }
}
