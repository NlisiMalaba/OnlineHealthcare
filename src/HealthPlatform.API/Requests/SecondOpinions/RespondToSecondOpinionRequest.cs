using HealthPlatform.Domain.SecondOpinions;

namespace HealthPlatform.API.Requests.SecondOpinions;

public sealed class RespondToSecondOpinionRequest
{
    public SecondOpinionResponseAction Action { get; init; }

    public string? ClinicalNotes { get; init; }

    public string? DeclineReason { get; init; }
}
