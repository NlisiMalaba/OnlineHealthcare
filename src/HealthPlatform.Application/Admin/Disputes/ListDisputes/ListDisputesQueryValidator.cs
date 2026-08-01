using FluentValidation;

namespace HealthPlatform.Application.Admin.Disputes.ListDisputes;

public sealed class ListDisputesQueryValidator : AbstractValidator<ListDisputesQuery>
{
    private static readonly HashSet<string> AllowedStatuses = ["open", "closed"];

    public ListDisputesQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, AdminDisputePolicies.MaxPageSize);

        RuleFor(x => x.Status)
            .Must(status => status is null || AllowedStatuses.Contains(status.Trim().ToLowerInvariant()))
            .WithMessage("Status must be one of: open, closed.");
    }
}
