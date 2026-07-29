using HealthPlatform.API.Requests.SecondOpinions;
using HealthPlatform.Application.SecondOpinions.RequestSecondOpinion;
using HealthPlatform.Application.SecondOpinions.RespondToSecondOpinion;

namespace HealthPlatform.API.Mapping;

public static class SecondOpinionCommandMapper
{
    public static RequestSecondOpinionCommand ToRequestCommand(RequestSecondOpinionRequest request) =>
        new(request.ConsultingDoctorId, request.SharedSections);

    public static RespondToSecondOpinionCommand ToRespondCommand(
        Guid secondOpinionId,
        RespondToSecondOpinionRequest request) =>
        new(secondOpinionId, request.Action, request.ClinicalNotes, request.DeclineReason);
}
