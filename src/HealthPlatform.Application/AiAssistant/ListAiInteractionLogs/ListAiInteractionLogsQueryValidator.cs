using FluentValidation;

namespace HealthPlatform.Application.AiAssistant.ListAiInteractionLogs;

public sealed class ListAiInteractionLogsQueryValidator : AbstractValidator<ListAiInteractionLogsQuery>
{
    public ListAiInteractionLogsQueryValidator()
    {
        RuleFor(query => query.FromUtc)
            .Must(value => !value.HasValue || value.Value.Kind == DateTimeKind.Utc)
            .WithMessage("FromUtc must be in UTC.");

        RuleFor(query => query.ToUtc)
            .Must(value => !value.HasValue || value.Value.Kind == DateTimeKind.Utc)
            .WithMessage("ToUtc must be in UTC.");

        RuleFor(query => query)
            .Must(query => !query.FromUtc.HasValue || !query.ToUtc.HasValue || query.FromUtc <= query.ToUtc)
            .WithMessage("FromUtc must be less than or equal to ToUtc.");
    }
}
