using System.Text.Json;
using HealthPlatform.Application.Audit;
using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.HealthRecords;
using HealthPlatform.Application.Identity;
using HealthPlatform.Domain.Audit;

namespace HealthPlatform.Application.SecondOpinions;

public sealed class SecondOpinionRestrictionAuditService(
    IAuditLogRepository auditLogRepository,
    IAuditContextAccessor auditContext,
    TimeProvider timeProvider) : ISecondOpinionRestrictionAuditService
{
    public Task LogViolationAttemptAsync(
        Guid doctorId,
        Guid patientId,
        Guid secondOpinionId,
        string operation,
        CancellationToken ct)
    {
        var timestampUtc = timeProvider.GetUtcNow().UtcDateTime;
        return auditLogRepository.AppendAsync(
            AuditLog.Create(
                doctorId,
                AuditActorType.Doctor,
                AuditActions.SecondOpinionRestrictionViolation,
                "second_opinion",
                secondOpinionId,
                timestampUtc,
                auditContext.IpAddress,
                auditContext.UserAgent,
                JsonSerializer.Serialize(new
                {
                    doctor_id = doctorId,
                    patient_id = patientId,
                    operation
                })),
            ct);
    }
}

public sealed class SecondOpinionRestrictionGuard(
    ISecondOpinionRepository secondOpinionRepository,
    IHealthRecordRepository healthRecordRepository,
    ISecondOpinionRestrictionAuditService auditService) : ISecondOpinionRestrictionGuard
{
    public async Task EnsureDoctorNotRestrictedAsync(
        Guid doctorId,
        Guid patientId,
        string operation,
        CancellationToken ct)
    {
        var activeGrant = await secondOpinionRepository.GetActiveGrantAsync(patientId, doctorId, ct);
        if (activeGrant is null)
        {
            return;
        }

        await auditService.LogViolationAttemptAsync(
            doctorId,
            patientId,
            activeGrant.Id,
            operation,
            ct);

        throw new AccessDeniedException(
            SecondOpinionErrorCodes.SecondOpinionRestricted,
            "Second opinion doctors cannot perform this action.");
    }

    public async Task EnsureDoctorNotRestrictedForHealthRecordAsync(
        Guid doctorId,
        Guid healthRecordId,
        string operation,
        CancellationToken ct)
    {
        var healthRecord = await healthRecordRepository.GetByIdAsync(healthRecordId, ct);
        if (healthRecord is null)
        {
            return;
        }

        await EnsureDoctorNotRestrictedAsync(doctorId, healthRecord.PatientId, operation, ct);
    }
}
