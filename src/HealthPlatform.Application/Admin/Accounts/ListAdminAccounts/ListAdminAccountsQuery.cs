using HealthPlatform.Application.Behaviors;

namespace HealthPlatform.Application.Admin.Accounts.ListAdminAccounts;

public sealed record ListAdminAccountsQuery(
    AdminAccountType? AccountType = null,
    string? Status = null,
    bool IncludeDeactivated = false,
    int Page = AdminAccountPolicies.DefaultPage,
    int PageSize = AdminAccountPolicies.DefaultPageSize) : IQuery<AdminAccountListDto>;
