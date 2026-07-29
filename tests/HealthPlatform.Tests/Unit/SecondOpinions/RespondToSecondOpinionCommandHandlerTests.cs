using HealthPlatform.Application.Audit;
using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Identity.RegisterPatient;
using HealthPlatform.Application.Identity.VerifyDoctorLicense;
using HealthPlatform.Application.SecondOpinions.RequestSecondOpinion;
using HealthPlatform.Application.SecondOpinions.RespondToSecondOpinion;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.SecondOpinions;
using HealthPlatform.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Unit.SecondOpinions;

public sealed class RespondToSecondOpinionCommandHandlerTests : IAsyncLifetime
{
    private PatientRegistrationTestHost _host = null!;

    public async Task InitializeAsync()
    {
        _host = new PatientRegistrationTestHost();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task Accept_attaches_response_to_health_record_and_notifies_patient()
    {
        var (secondOpinion, consultingDoctor, patient) = await SeedSecondOpinionAsync();
        _host.CurrentUser.UserId = consultingDoctor.UserId;
        const string clinicalNotes = "Recommend repeat imaging in 6 weeks and continue current medication regimen.";

        var result = await _host.Sender.Send(
            new RespondToSecondOpinionCommand(
                secondOpinion.Id,
                SecondOpinionResponseAction.Accept,
                clinicalNotes,
                null),
            CancellationToken.None);

        Assert.Equal("completed", result.Status);
        Assert.Equal(clinicalNotes, result.ClinicalNotes);
        Assert.NotNull(result.ResponseEntryId);
        Assert.NotNull(result.RespondedAtUtc);

        var stored = await _host.DbContext.SecondOpinions.SingleAsync(x => x.Id == secondOpinion.Id);
        Assert.Equal(SecondOpinionStatus.Completed, stored.Status);
        Assert.Equal(clinicalNotes, stored.ClinicalNotes);

        Assert.Single(_host.HealthRecordEntryRepository.SecondOpinionResponses);
        var responseEntry = _host.HealthRecordEntryRepository.SecondOpinionResponses[0];
        Assert.Equal(secondOpinion.Id, responseEntry.SecondOpinionId);
        Assert.Equal(clinicalNotes, responseEntry.ClinicalNotes);

        Assert.Single(_host.SecondOpinionRespondedNotifier.Calls);
        var notification = _host.SecondOpinionRespondedNotifier.Calls[0];
        Assert.Equal(patient.UserId, notification.PatientUserId);
        Assert.Equal(consultingDoctor.UserId, notification.ConsultingDoctorUserId);
        Assert.Equal("completed", notification.Status);
        Assert.Equal(clinicalNotes, notification.ClinicalNotes);

        await AssertAccessRevokedAsync(secondOpinion.Id, consultingDoctor.Id, patient.Id);
    }

    [Fact]
    public async Task Decline_revokes_shared_access_and_logs_revocation()
    {
        var (secondOpinion, consultingDoctor, patient) = await SeedSecondOpinionAsync();
        const string declineReason = "Unable to provide second opinion without recent imaging.";
        _host.CurrentUser.UserId = consultingDoctor.UserId;

        var result = await _host.Sender.Send(
            new RespondToSecondOpinionCommand(
                secondOpinion.Id,
                SecondOpinionResponseAction.Decline,
                null,
                declineReason),
            CancellationToken.None);

        Assert.Equal("declined", result.Status);
        Assert.NotNull(result.AccessRevokedAtUtc);

        await AssertAccessRevokedAsync(secondOpinion.Id, consultingDoctor.Id, patient.Id);
    }

    [Fact]
    public async Task Decline_requires_consulting_doctor_and_notifies_patient()
    {
        var (secondOpinion, consultingDoctor, patient) = await SeedSecondOpinionAsync();
        const string declineReason = "Unable to provide second opinion without recent imaging.";
        _host.CurrentUser.UserId = consultingDoctor.UserId;

        var result = await _host.Sender.Send(
            new RespondToSecondOpinionCommand(
                secondOpinion.Id,
                SecondOpinionResponseAction.Decline,
                null,
                declineReason),
            CancellationToken.None);

        Assert.Equal("declined", result.Status);
        Assert.Equal(declineReason, result.DeclineReason);
        Assert.Null(result.ResponseEntryId);

        Assert.Single(_host.SecondOpinionRespondedNotifier.Calls);
        var notification = _host.SecondOpinionRespondedNotifier.Calls[0];
        Assert.Equal(patient.UserId, notification.PatientUserId);
        Assert.Equal(declineReason, notification.DeclineReason);
    }

    [Fact]
    public async Task Respond_rejects_non_consulting_doctor()
    {
        var (secondOpinion, _, _) = await SeedSecondOpinionAsync();
        var outsiderDoctor = await SeedVerifiedDoctorAsync("outsider");
        _host.CurrentUser.UserId = outsiderDoctor.UserId;

        var ex = await Assert.ThrowsAsync<AccessDeniedException>(() => _host.Sender.Send(
            new RespondToSecondOpinionCommand(
                secondOpinion.Id,
                SecondOpinionResponseAction.Decline,
                null,
                "No availability"),
            CancellationToken.None));

        Assert.Equal("SECOND_OPINION_ACCESS_DENIED", ex.Code);
    }

    [Fact]
    public async Task Respond_rejects_already_completed_request()
    {
        var (secondOpinion, consultingDoctor, _) = await SeedSecondOpinionAsync();
        _host.CurrentUser.UserId = consultingDoctor.UserId;

        await _host.Sender.Send(
            new RespondToSecondOpinionCommand(
                secondOpinion.Id,
                SecondOpinionResponseAction.Accept,
                "Initial response with recommendations.",
                null),
            CancellationToken.None);

        _host.SecondOpinionRespondedNotifier.Calls.Clear();

        var ex = await Assert.ThrowsAsync<DomainException>(() => _host.Sender.Send(
            new RespondToSecondOpinionCommand(
                secondOpinion.Id,
                SecondOpinionResponseAction.Decline,
                null,
                "Too late"),
            CancellationToken.None));

        Assert.Equal("SECOND_OPINION_RESPONSE_NOT_ALLOWED", ex.Code);
    }

    private async Task AssertAccessRevokedAsync(Guid secondOpinionId, Guid consultingDoctorId, Guid patientId)
    {
        var stored = await _host.DbContext.SecondOpinions.SingleAsync(x => x.Id == secondOpinionId);
        Assert.NotNull(stored.AccessRevokedAtUtc);

        var healthRecord = await _host.DbContext.HealthRecords.SingleAsync(x => x.PatientId == patientId);
        var accessGrant = await _host.DbContext.HealthRecordAccesses.SingleAsync(
            x => x.HealthRecordId == healthRecord.Id && x.GrantedToDoctorId == consultingDoctorId);
        Assert.NotNull(accessGrant.RevokedAtUtc);

        var revokeAudit = await _host.DbContext.AuditLogs.SingleAsync(
            x => x.Action == AuditActions.HealthRecordAccessRevoked
                && x.ActorId == patientId
                && x.ResourceId == healthRecord.Id);
        Assert.Equal("health_record", revokeAudit.ResourceType);
    }

    private async Task<(SecondOpinion SecondOpinion, Doctor ConsultingDoctor, Patient Patient)> SeedSecondOpinionAsync()
    {
        var patient = await SeedPatientAsync();
        var consultingDoctor = await SeedVerifiedDoctorAsync("consulting");
        _host.CurrentUser.UserId = patient.UserId;

        var result = await _host.Sender.Send(
            new RequestSecondOpinionCommand(
                consultingDoctor.Id,
                ["diagnoses", "lab_results"]),
            CancellationToken.None);

        var secondOpinion = await _host.DbContext.SecondOpinions.SingleAsync(x => x.Id == result.Id);
        _host.SecondOpinionRespondedNotifier.Calls.Clear();
        return (secondOpinion, consultingDoctor, patient);
    }

    private async Task<Doctor> SeedVerifiedDoctorAsync(string suffix)
    {
        var registration = await _host.Sender.Send(
            DoctorRegistrationTestData.CreateValidCommand($"doctor-{suffix}-{Guid.NewGuid():N}@example.com"),
            CancellationToken.None);
        await _host.Sender.Send(new VerifyDoctorLicenseCommand(registration.DoctorId), CancellationToken.None);
        return await _host.DbContext.Doctors.SingleAsync(d => d.Id == registration.DoctorId);
    }

    private async Task<Patient> SeedPatientAsync(string suffix = "respond")
    {
        await _host.Sender.Send(
            new RegisterPatientCommand(
                PatientAuthProvider.Email,
                "Second Opinion Patient",
                null,
                $"patient-{suffix}-{Guid.NewGuid():N}@example.com",
                PatientRegistrationTestHost.ValidPassword,
                null),
            CancellationToken.None);

        return await _host.DbContext.Patients
            .OrderByDescending(p => p.CreatedAtUtc)
            .FirstAsync();
    }
}
