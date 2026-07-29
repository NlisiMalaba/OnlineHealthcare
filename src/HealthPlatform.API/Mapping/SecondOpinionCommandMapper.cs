using HealthPlatform.API.Requests.SecondOpinions;
using HealthPlatform.Application.SecondOpinions.RequestSecondOpinion;

namespace HealthPlatform.API.Mapping;

public static class SecondOpinionCommandMapper
{
    public static RequestSecondOpinionCommand ToRequestCommand(RequestSecondOpinionRequest request) =>
        new(request.ConsultingDoctorId, request.SharedSections);
}
