using FluentValidation;

namespace HealthPlatform.Application.Admin.Accounts.GetAdminAccount;

public sealed class GetAdminAccountQueryValidator : AbstractValidator<GetAdminAccountQuery>
{
    public GetAdminAccountQueryValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty();
        RuleFor(x => x.AccountType).IsInEnum();
    }
}
