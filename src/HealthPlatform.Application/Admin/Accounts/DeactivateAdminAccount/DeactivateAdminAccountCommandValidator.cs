using FluentValidation;

namespace HealthPlatform.Application.Admin.Accounts.DeactivateAdminAccount;

public sealed class DeactivateAdminAccountCommandValidator : AbstractValidator<DeactivateAdminAccountCommand>
{
    public DeactivateAdminAccountCommandValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty();
        RuleFor(x => x.AccountType).IsInEnum();
    }
}
