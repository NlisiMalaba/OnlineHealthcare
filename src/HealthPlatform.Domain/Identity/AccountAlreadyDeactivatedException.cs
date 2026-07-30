namespace HealthPlatform.Domain.Identity;

public sealed class AccountAlreadyDeactivatedException(string accountType, Guid accountId)
    : Exception($"{accountType} account '{accountId}' is already deactivated.")
{
    public string AccountType { get; } = accountType;

    public Guid AccountId { get; } = accountId;
}
