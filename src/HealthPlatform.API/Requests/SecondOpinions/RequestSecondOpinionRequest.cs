namespace HealthPlatform.API.Requests.SecondOpinions;

public sealed class RequestSecondOpinionRequest
{
    public Guid ConsultingDoctorId { get; init; }

    public IReadOnlyList<string> SharedSections { get; init; } = [];
}
