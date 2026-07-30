using FluentValidation;

namespace HealthPlatform.Application.Admin.Accounts.ApproveAdminAccount;

public sealed class ApproveAdminAccountCommandValidator : AbstractValidator<ApproveAdminAccountCommand>
{
    public ApproveAdminAccountCommandValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty();
        RuleFor(x => x.AccountType).IsInEnum();
    }
}
