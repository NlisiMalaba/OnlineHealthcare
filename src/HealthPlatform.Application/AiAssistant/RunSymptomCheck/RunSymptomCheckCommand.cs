using HealthPlatform.Application.Behaviors;

namespace HealthPlatform.Application.AiAssistant.RunSymptomCheck;

public sealed record RunSymptomCheckCommand(
    IReadOnlyList<string> Symptoms,
    string? SymptomText,
    string? VoiceTranscript,
    AiInputModality InputModality,
    string? Language) : ICommand<SymptomCheckResultDto>;
