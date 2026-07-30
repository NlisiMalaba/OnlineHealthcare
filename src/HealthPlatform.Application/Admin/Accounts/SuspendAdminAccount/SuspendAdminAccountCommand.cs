using HealthPlatform.Application.Behaviors;

namespace HealthPlatform.Application.Admin.Accounts.SuspendAdminAccount;

public sealed record SuspendAdminAccountCommand(AdminAccountType AccountType, Guid AccountId)
    : ICommand<AdminAccountDto>;
