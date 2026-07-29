using HealthPlatform.Domain.SecondOpinions;

namespace HealthPlatform.Application.SecondOpinions;

public static class SecondOpinionMappings
{
    public static SecondOpinionDto ToDto(this SecondOpinion secondOpinion) =>
        new(
            secondOpinion.Id,
            secondOpinion.PatientId,
            secondOpinion.ConsultingDoctorId,
            secondOpinion.SharedSections,
            secondOpinion.Status.ToString().ToLowerInvariant(),
            secondOpinion.ClinicalNotes,
            secondOpinion.DeclineReason,
            secondOpinion.ResponseEntryId,
            secondOpinion.AccessGrantedAtUtc,
            secondOpinion.AccessRevokedAtUtc,
            secondOpinion.RespondedAtUtc,
            secondOpinion.CreatedAtUtc);
}
