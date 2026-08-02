using HealthPlatform.Application.Behaviors;

namespace HealthPlatform.Application.AiAssistant.AskAiAssistant;

public sealed record AskAiAssistantCommand(
    string Question,
    string? Language) : ICommand<AskAiAssistantResultDto>;
