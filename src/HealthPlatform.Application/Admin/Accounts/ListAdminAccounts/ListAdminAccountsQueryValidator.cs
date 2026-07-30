using FluentValidation;

namespace HealthPlatform.Application.Admin.Accounts.ListAdminAccounts;

public sealed class ListAdminAccountsQueryValidator : AbstractValidator<ListAdminAccountsQuery>
{
    private static readonly HashSet<string> AllowedStatuses =
    [
        "pending",
        "verified",
        "rejected",
        "suspended",
        "deactivated"
    ];

    public ListAdminAccountsQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, AdminAccountPolicies.MaxPageSize);

        RuleFor(x => x.Status)
            .Must(status => status is null || AllowedStatuses.Contains(status.Trim().ToLowerInvariant()))
            .WithMessage("Status must be one of: pending, verified, rejected, suspended, deactivated.");
    }
}
