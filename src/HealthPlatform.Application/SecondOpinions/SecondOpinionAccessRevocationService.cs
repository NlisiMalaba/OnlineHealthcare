using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.HealthRecords;
using HealthPlatform.Application.Identity;
using HealthPlatform.Domain.SecondOpinions;

namespace HealthPlatform.Application.SecondOpinions;

public sealed class SecondOpinionAccessRevocationService(
    IHealthRecordRepository healthRecordRepository,
    IHealthRecordAccessRepository healthRecordAccessRepository,
    IHealthRecordAccessAuditService healthRecordAccessAuditService) : ISecondOpinionAccessRevocationService
{
    public async Task RevokeAccessAsync(SecondOpinion secondOpinion, DateTime revokedAtUtc, CancellationToken ct)
    {
        var healthRecord = await healthRecordRepository.GetByPatientIdAsync(secondOpinion.PatientId, ct)
            ?? throw new NotFoundException(
                SecondOpinionErrorCodes.HealthRecordNotFound,
                "Patient health record was not found.");

        var activeGrant = await healthRecordAccessRepository.GetLatestGrantAsync(
            healthRecord.Id,
            secondOpinion.ConsultingDoctorId,
            ct);

        if (activeGrant is not null && activeGrant.IsActive)
        {
            activeGrant.Revoke(revokedAtUtc);
            await healthRecordAccessRepository.UpdateAsync(activeGrant, ct);
            await healthRecordAccessAuditService.LogRevokeAsync(
                secondOpinion.PatientId,
                healthRecord.Id,
                secondOpinion.ConsultingDoctorId,
                ct);
        }

        secondOpinion.RevokeAccess(revokedAtUtc);
    }
}
