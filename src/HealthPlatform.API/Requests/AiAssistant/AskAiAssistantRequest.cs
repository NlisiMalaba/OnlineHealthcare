namespace HealthPlatform.API.Requests.AiAssistant;

public sealed class AskAiAssistantRequest
{
    public string Question { get; init; } = string.Empty;

    public string? Language { get; init; }
}
