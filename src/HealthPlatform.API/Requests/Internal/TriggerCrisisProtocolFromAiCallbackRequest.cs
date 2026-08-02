namespace HealthPlatform.API.Requests.Internal;

public sealed class TriggerCrisisProtocolFromAiCallbackRequest
{
    public Guid PatientId { get; init; }

    public string Source { get; init; } = "ai_assistant";

    public List<string> MatchedKeywords { get; init; } = [];
}
