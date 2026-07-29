using FsCheck.Xunit;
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
using HealthPlatform.Tests.Arbitraries;
using HealthPlatform.Tests.Support;
using Microsoft.EntityFrameworkCore;

namespace HealthPlatform.Tests.Properties;

public sealed class SecondOpinionAccessRestrictionsPropertyTests
{
    private static readonly DateTime ReferenceNowUtc = new(2026, 7, 29, 10, 0, 0, DateTimeKind.Utc);

    // Feature: online-healthcare-platform, Property 37: Second Opinion Access Restrictions
    [Property(Arbitrary = [typeof(SecondOpinionRestrictionArbitraries)], MaxTest = 500)]
    public bool Restricted_operations_are_rejected_and_audited_for_active_second_opinion_grants(
        SecondOpinionRestrictionCase input) =>
        RunRestrictionInvariantAsync(input).GetAwaiter().GetResult();

    private static async Task<bool> RunRestrictionInvariantAsync(SecondOpinionRestrictionCase input)
    {
        var clock = new FakeTimeProvider(ReferenceNowUtc);
        await using var host = new PatientRegistrationTestHost(timeProvider: clock);

        var patient = await SeedPatientAsync(host);
        var consultingDoctor = await SeedVerifiedDoctorAsync(host);
        var sharedSections = SecondOpinionRestrictionArbitraries.ResolveSharedSections(input.SharedSectionCount);

        host.CurrentUser.UserId = patient.UserId;
        var secondOpinion = await host.Sender.Send(
            new RequestSecondOpinionCommand(consultingDoctor.Id, sharedSections),
            CancellationToken.None);

        var activeGrant = await host.DbContext.SecondOpinions
            .AsNoTracking()
            .SingleAsync(x => x.Id == secondOpinion.Id);

        if (activeGrant.AccessGrantedAtUtc is null || activeGrant.AccessRevokedAtUtc is not null)
        {
            return false;
        }

        var violationsBefore = await CountRestrictionViolationsAsync(host, consultingDoctor.Id, secondOpinion.Id);
        host.CurrentUser.UserId = consultingDoctor.UserId;

        try
        {
            await AttemptRestrictedOperationAsync(host, input, patient, consultingDoctor);
            return false;
        }
        catch (AccessDeniedException ex)
        {
            if (ex.Code != SecondOpinionErrorCodes.SecondOpinionRestricted)
            {
                return false;
            }

            var violationsAfter = await CountRestrictionViolationsAsync(host, consultingDoctor.Id, secondOpinion.Id);
            if (violationsAfter != violationsBefore + 1)
            {
                return false;
            }

            var latestViolation = await host.DbContext.AuditLogs
                .AsNoTracking()
                .Where(log =>
                    log.Action == AuditActions.SecondOpinionRestrictionViolation
                    && log.ActorId == consultingDoctor.Id
                    && log.ResourceId == secondOpinion.Id)
                .OrderByDescending(log => log.TimestampUtc)
                .FirstAsync();

            return latestViolation.ResourceType == "second_opinion"
                && latestViolation.MetadataJson is not null
                && latestViolation.MetadataJson.Contains(
                    SecondOpinionRestrictionArbitraries.MapOperation(input.Operation),
                    StringComparison.Ordinal);
        }
    }

    private static async Task AttemptRestrictedOperationAsync(
        PatientRegistrationTestHost host,
        SecondOpinionRestrictionCase input,
        Patient patient,
        Doctor consultingDoctor)
    {
        switch (input.Operation)
        {
            case SecondOpinionRestrictedOperationKind.IssuePrescription:
                await host.Sender.Send(
                    new CreatePrescriptionCommand(
                        patient.Id,
                        "Amoxicillin",
                        "500mg",
                        "Twice daily",
                        7,
                        null,
                        null,
                        null),
                    CancellationToken.None);
                break;
            case SecondOpinionRestrictedOperationKind.CancelPrescription:
            case SecondOpinionRestrictedOperationKind.UpdateHealthRecordEntry:
            case SecondOpinionRestrictedOperationKind.DeleteHealthRecordEntry:
                await InvokeGuardAsync(
                    host,
                    consultingDoctor.Id,
                    patient.Id,
                    SecondOpinionRestrictionArbitraries.MapOperation(input.Operation));
                break;
            case SecondOpinionRestrictedOperationKind.CreateHealthRecordEntry:
                var healthRecord = await host.DbContext.HealthRecords
                    .AsNoTracking()
                    .SingleAsync(record => record.PatientId == patient.Id);

                await host.Sender.Send(
                    new CreateHealthRecordEntryCommand(
                        healthRecord.Id,
                        HealthRecordEntryType.ConsultationNote,
                        new HealthRecordEntryContentPayload(
                            ConsultationNote: new ConsultationNoteContent("Unauthorized consultation note.", null)),
                        true),
                    CancellationToken.None);
                break;
            case SecondOpinionRestrictedOperationKind.AssignCarePlan:
            case SecondOpinionRestrictedOperationKind.CreateDoctorLabOrder:
                await InvokeGuardAsync(
                    host,
                    consultingDoctor.Id,
                    patient.Id,
                    SecondOpinionRestrictionArbitraries.MapOperation(input.Operation));
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(input.Operation), input.Operation, null);
        }
    }

    private static Task InvokeGuardAsync(
        PatientRegistrationTestHost host,
        Guid doctorId,
        Guid patientId,
        string operation)
    {
        var guard = host.GetRequiredService<ISecondOpinionRestrictionGuard>();
        return guard.EnsureDoctorNotRestrictedAsync(doctorId, patientId, operation, CancellationToken.None);
    }

    private static Task<int> CountRestrictionViolationsAsync(
        PatientRegistrationTestHost host,
        Guid doctorId,
        Guid secondOpinionId) =>
        host.DbContext.AuditLogs
            .AsNoTracking()
            .CountAsync(log =>
                log.Action == AuditActions.SecondOpinionRestrictionViolation
                && log.ActorId == doctorId
                && log.ResourceId == secondOpinionId);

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
                "Property Second Opinion Patient",
                null,
                $"property-so-{Guid.NewGuid():N}@example.com",
                PatientRegistrationTestHost.ValidPassword,
                null),
            CancellationToken.None);

        return await host.DbContext.Patients.OrderByDescending(p => p.CreatedAtUtc).FirstAsync();
    }
}
