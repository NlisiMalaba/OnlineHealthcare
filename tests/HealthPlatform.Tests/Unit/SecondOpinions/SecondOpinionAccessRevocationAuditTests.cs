using HealthPlatform.Application.Audit;
using HealthPlatform.Application.Identity.RegisterPatient;
using HealthPlatform.Application.Identity.VerifyDoctorLicense;
using HealthPlatform.Application.SecondOpinions.RequestSecondOpinion;
using HealthPlatform.Application.SecondOpinions.RespondToSecondOpinion;
using HealthPlatform.Domain.Audit;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.SecondOpinions;
using HealthPlatform.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Unit.SecondOpinions;

public sealed class SecondOpinionAccessRevocationAuditTests : IAsyncLifetime
{
    private static readonly DateTime ReferenceNowUtc = new(2026, 7, 29, 14, 30, 0, DateTimeKind.Utc);

    private PatientRegistrationTestHost _host = null!;

    public async Task InitializeAsync()
    {
        _host = new PatientRegistrationTestHost(timeProvider: new FakeTimeProvider(ReferenceNowUtc));
        await Task.CompletedTask;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Theory]
    [InlineData(SecondOpinionResponseAction.Accept, "Recommend follow-up in four weeks.")]
    [InlineData(SecondOpinionResponseAction.Decline, "Unable to review without recent imaging.")]
    public async Task Terminal_response_logs_access_revocation_with_timestamp_and_consulting_doctor(
        SecondOpinionResponseAction action,
        string responseText)
    {
        var (secondOpinionId, consultingDoctor, patient, healthRecordId) = await SeedPendingSecondOpinionAsync();
        _host.CurrentUser.UserId = consultingDoctor.UserId;

        var result = action == SecondOpinionResponseAction.Accept
            ? await _host.Sender.Send(
                new RespondToSecondOpinionCommand(secondOpinionId, action, responseText, null),
                CancellationToken.None)
            : await _host.Sender.Send(
                new RespondToSecondOpinionCommand(secondOpinionId, action, null, responseText),
                CancellationToken.None);

        Assert.Equal(ReferenceNowUtc, result.AccessRevokedAtUtc);
        Assert.Equal(ReferenceNowUtc, result.RespondedAtUtc);

        var revokeAudit = await _host.DbContext.AuditLogs.SingleAsync(
            log => log.Action == AuditActions.HealthRecordAccessRevoked
                && log.ResourceId == healthRecordId);

        Assert.Equal(patient.Id, revokeAudit.ActorId);
        Assert.Equal(AuditActorType.Patient, revokeAudit.ActorType);
        Assert.Equal("health_record", revokeAudit.ResourceType);
        Assert.Equal(ReferenceNowUtc, revokeAudit.TimestampUtc);
        Assert.Contains(consultingDoctor.Id.ToString(), revokeAudit.MetadataJson, StringComparison.Ordinal);

        var accessGrant = await _host.DbContext.HealthRecordAccesses.SingleAsync(
            grant => grant.HealthRecordId == healthRecordId
                && grant.GrantedToDoctorId == consultingDoctor.Id);
        Assert.Equal(ReferenceNowUtc, accessGrant.RevokedAtUtc);
    }

    private async Task<(Guid SecondOpinionId, Doctor ConsultingDoctor, Patient Patient, Guid HealthRecordId)>
        SeedPendingSecondOpinionAsync()
    {
        var patient = await SeedPatientAsync();
        var consultingDoctor = await SeedVerifiedDoctorAsync();
        _host.CurrentUser.UserId = patient.UserId;

        var result = await _host.Sender.Send(
            new RequestSecondOpinionCommand(consultingDoctor.Id, ["diagnoses"]),
            CancellationToken.None);

        var healthRecord = await _host.DbContext.HealthRecords.SingleAsync(x => x.PatientId == patient.Id);
        return (result.Id, consultingDoctor, patient, healthRecord.Id);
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
                "Revocation Audit Patient",
                null,
                $"revoke-audit-{Guid.NewGuid():N}@example.com",
                PatientRegistrationTestHost.ValidPassword,
                null),
            CancellationToken.None);

        return await _host.DbContext.Patients
            .OrderByDescending(p => p.CreatedAtUtc)
            .FirstAsync();
    }
}
