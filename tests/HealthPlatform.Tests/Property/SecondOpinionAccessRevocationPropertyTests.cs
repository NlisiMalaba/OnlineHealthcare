using FsCheck.Xunit;
using HealthPlatform.Application.Audit;
using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.HealthRecords.ListHealthRecordEntries;
using HealthPlatform.Application.Identity.RegisterPatient;
using HealthPlatform.Application.Identity.VerifyDoctorLicense;
using HealthPlatform.Application.SecondOpinions.RequestSecondOpinion;
using HealthPlatform.Application.SecondOpinions.RespondToSecondOpinion;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.SecondOpinions;
using HealthPlatform.Tests.Arbitraries;
using HealthPlatform.Tests.Support;
using Microsoft.EntityFrameworkCore;

namespace HealthPlatform.Tests.Properties;

public sealed class SecondOpinionAccessRevocationPropertyTests
{
    private static readonly DateTime ReferenceNowUtc = new(2026, 7, 29, 12, 0, 0, DateTimeKind.Utc);

    // Feature: online-healthcare-platform, Property 38: Second Opinion Access Revocation
    [Property(Arbitrary = [typeof(SecondOpinionAccessRevocationArbitraries)], MaxTest = 100)]
    public bool Terminal_response_revokes_shared_access_and_logs_revocation(
        SecondOpinionAccessRevocationCase input) =>
        RunRevocationInvariantAsync(input).GetAwaiter().GetResult();

    private static async Task<bool> RunRevocationInvariantAsync(SecondOpinionAccessRevocationCase input)
    {
        var clock = new FakeTimeProvider(ReferenceNowUtc);
        await using var host = new PatientRegistrationTestHost(timeProvider: clock);

        var patient = await SeedPatientAsync(host);
        var consultingDoctor = await SeedVerifiedDoctorAsync(host);
        var sharedSections = SecondOpinionAccessRevocationArbitraries.ResolveSharedSections(input.SharedSectionCount);

        host.CurrentUser.UserId = patient.UserId;
        var requested = await host.Sender.Send(
            new RequestSecondOpinionCommand(consultingDoctor.Id, sharedSections),
            CancellationToken.None);

        var healthRecord = await host.DbContext.HealthRecords
            .AsNoTracking()
            .SingleAsync(record => record.PatientId == patient.Id);

        var grantBefore = await host.DbContext.HealthRecordAccesses
            .AsNoTracking()
            .SingleAsync(access =>
                access.HealthRecordId == healthRecord.Id
                && access.GrantedToDoctorId == consultingDoctor.Id);

        if (grantBefore.RevokedAtUtc is not null)
        {
            return false;
        }

        host.CurrentUser.UserId = consultingDoctor.UserId;
        var responseText = SecondOpinionAccessRevocationArbitraries.ResolveResponseText(input);

        var result = input.Action switch
        {
            SecondOpinionResponseAction.Accept => await host.Sender.Send(
                new RespondToSecondOpinionCommand(
                    requested.Id,
                    SecondOpinionResponseAction.Accept,
                    responseText,
                    null),
                CancellationToken.None),
            SecondOpinionResponseAction.Decline => await host.Sender.Send(
                new RespondToSecondOpinionCommand(
                    requested.Id,
                    SecondOpinionResponseAction.Decline,
                    null,
                    responseText),
                CancellationToken.None),
            _ => throw new ArgumentOutOfRangeException(nameof(input.Action), input.Action, null)
        };

        var expectedStatus = input.Action == SecondOpinionResponseAction.Accept ? "completed" : "declined";
        if (!string.Equals(result.Status, expectedStatus, StringComparison.Ordinal)
            || result.AccessRevokedAtUtc is null)
        {
            return false;
        }

        var stored = await host.DbContext.SecondOpinions
            .AsNoTracking()
            .SingleAsync(secondOpinion => secondOpinion.Id == requested.Id);

        var expectedDomainStatus = input.Action == SecondOpinionResponseAction.Accept
            ? SecondOpinionStatus.Completed
            : SecondOpinionStatus.Declined;

        if (stored.Status != expectedDomainStatus || stored.AccessRevokedAtUtc is null)
        {
            return false;
        }

        var grantAfter = await host.DbContext.HealthRecordAccesses
            .AsNoTracking()
            .SingleAsync(access =>
                access.HealthRecordId == healthRecord.Id
                && access.GrantedToDoctorId == consultingDoctor.Id);

        if (grantAfter.RevokedAtUtc is null
            || grantAfter.RevokedAtUtc != result.AccessRevokedAtUtc)
        {
            return false;
        }

        var revokeAudit = await host.DbContext.AuditLogs
            .AsNoTracking()
            .SingleOrDefaultAsync(log =>
                log.Action == AuditActions.HealthRecordAccessRevoked
                && log.ResourceId == healthRecord.Id
                && log.ActorId == patient.Id);

        if (revokeAudit is null
            || revokeAudit.ResourceType != "health_record"
            || revokeAudit.MetadataJson is null
            || !revokeAudit.MetadataJson.Contains(consultingDoctor.Id.ToString(), StringComparison.Ordinal))
        {
            return false;
        }

        try
        {
            await host.Sender.Send(new ListHealthRecordEntriesQuery(healthRecord.Id), CancellationToken.None);
            return false;
        }
        catch (AccessDeniedException ex) when (ex.Code == "ACCESS_DENIED")
        {
            return true;
        }
    }

    private static async Task<Doctor> SeedVerifiedDoctorAsync(PatientRegistrationTestHost host)
    {
        var registration = await host.Sender.Send(
            DoctorRegistrationTestData.CreateValidCommand(),
            CancellationToken.None);
        await host.Sender.Send(new VerifyDoctorLicenseCommand(registration.DoctorId), CancellationToken.None);
        return await host.DbContext.Doctors.SingleAsync(d => d.Id == registration.DoctorId);
    }

    private static async Task<Patient> SeedPatientAsync(PatientRegistrationTestHost host)
    {
        await host.Sender.Send(
            new RegisterPatientCommand(
                PatientAuthProvider.Email,
                "Property Second Opinion Revocation Patient",
                null,
                $"property-so-revoke-{Guid.NewGuid():N}@example.com",
                PatientRegistrationTestHost.ValidPassword,
                null),
            CancellationToken.None);

        return await host.DbContext.Patients.OrderByDescending(p => p.CreatedAtUtc).FirstAsync();
    }
}
