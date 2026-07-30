using HealthPlatform.Application.Behaviors;

namespace HealthPlatform.Application.Admin.Accounts.ApproveAdminAccount;

public sealed record ApproveAdminAccountCommand(AdminAccountType AccountType, Guid AccountId)
    : ICommand<AdminAccountDto>;
