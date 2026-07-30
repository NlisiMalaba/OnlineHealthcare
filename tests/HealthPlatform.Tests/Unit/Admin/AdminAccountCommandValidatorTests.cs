using FluentValidation.TestHelper;
using HealthPlatform.Application.Admin.Accounts;
using HealthPlatform.Application.Admin.Accounts.ApproveAdminAccount;
using HealthPlatform.Application.Admin.Accounts.DeactivateAdminAccount;
using HealthPlatform.Application.Admin.Accounts.GetAdminAccount;
using HealthPlatform.Application.Admin.Accounts.ListAdminAccounts;
using HealthPlatform.Application.Admin.Accounts.SuspendAdminAccount;
using Xunit;

namespace HealthPlatform.Tests.Unit.Admin;

public sealed class AdminAccountCommandValidatorTests
{
    [Fact]
    public void Approve_validator_rejects_empty_account_id()
    {
        var result = new ApproveAdminAccountCommandValidator()
            .TestValidate(new ApproveAdminAccountCommand(AdminAccountType.Doctor, Guid.Empty));

        result.ShouldHaveValidationErrorFor(x => x.AccountId);
    }

    [Fact]
    public void Suspend_validator_accepts_valid_command()
    {
        var result = new SuspendAdminAccountCommandValidator()
            .TestValidate(new SuspendAdminAccountCommand(AdminAccountType.Pharmacy, Guid.CreateVersion7()));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Deactivate_validator_rejects_empty_account_id()
    {
        var result = new DeactivateAdminAccountCommandValidator()
            .TestValidate(new DeactivateAdminAccountCommand(AdminAccountType.LabPartner, Guid.Empty));

        result.ShouldHaveValidationErrorFor(x => x.AccountId);
    }

    [Fact]
    public void Get_validator_rejects_empty_account_id()
    {
        var result = new GetAdminAccountQueryValidator()
            .TestValidate(new GetAdminAccountQuery(AdminAccountType.Doctor, Guid.Empty));

        result.ShouldHaveValidationErrorFor(x => x.AccountId);
    }

    [Fact]
    public void List_validator_rejects_invalid_status()
    {
        var result = new ListAdminAccountsQueryValidator()
            .TestValidate(new ListAdminAccountsQuery(Status: "unknown"));

        result.ShouldHaveValidationErrorFor(x => x.Status);
    }

    [Fact]
    public void List_validator_rejects_page_size_above_max()
    {
        var result = new ListAdminAccountsQueryValidator()
            .TestValidate(new ListAdminAccountsQuery(PageSize: AdminAccountPolicies.MaxPageSize + 1));

        result.ShouldHaveValidationErrorFor(x => x.PageSize);
    }
}
