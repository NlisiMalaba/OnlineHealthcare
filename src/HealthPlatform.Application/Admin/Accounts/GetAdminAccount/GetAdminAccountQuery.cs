using HealthPlatform.Application.Behaviors;

namespace HealthPlatform.Application.Admin.Accounts.GetAdminAccount;

public sealed record GetAdminAccountQuery(AdminAccountType AccountType, Guid AccountId)
    : IQuery<AdminAccountDto>;
