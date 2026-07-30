using HealthPlatform.Application.Behaviors;

namespace HealthPlatform.Application.Admin.Accounts.DeactivateAdminAccount;

public sealed record DeactivateAdminAccountCommand(AdminAccountType AccountType, Guid AccountId)
    : ICommand<AdminAccountDto>;
