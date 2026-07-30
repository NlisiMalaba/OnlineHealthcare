namespace HealthPlatform.Application.Admin.Accounts;

public static class AdminAccountErrorCodes
{
    public const string AccountNotFound = "ADMIN_ACCOUNT_NOT_FOUND";
    public const string InvalidAccountState = "INVALID_ACCOUNT_STATE";
    public const string AccountAlreadyDeactivated = "ACCOUNT_ALREADY_DEACTIVATED";
}

public static class AdminAccountPolicies
{
    public const int DefaultPage = 1;
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;
}
