using FluentValidation;

namespace HealthPlatform.Application.Admin.Accounts.SuspendAdminAccount;

public sealed class SuspendAdminAccountCommandValidator : AbstractValidator<SuspendAdminAccountCommand>
{
    public SuspendAdminAccountCommandValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty();
        RuleFor(x => x.AccountType).IsInEnum();
    }
}
