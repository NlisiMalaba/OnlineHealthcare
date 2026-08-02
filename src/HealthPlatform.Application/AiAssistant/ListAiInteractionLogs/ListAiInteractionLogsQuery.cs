using HealthPlatform.Application.Behaviors;

namespace HealthPlatform.Application.AiAssistant.ListAiInteractionLogs;

public sealed record ListAiInteractionLogsQuery(
    DateTime? FromUtc = null,
    DateTime? ToUtc = null) : IQuery<IReadOnlyList<AiInteractionLogDto>>;
