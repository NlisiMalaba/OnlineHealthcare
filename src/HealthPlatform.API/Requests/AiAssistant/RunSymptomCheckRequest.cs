namespace HealthPlatform.API.Requests.AiAssistant;

public sealed class RunSymptomCheckRequest
{
    public List<string> Symptoms { get; init; } = [];

    public string? SymptomText { get; init; }

    public string? VoiceTranscript { get; init; }

    public string InputModality { get; init; } = "text";

    public string? Language { get; init; }
}
