namespace HealthPlatform.Application.Admin.Accounts;

public static class AdminAccountMappings
{
    public static AdminAccountDto ToDto(this AdminAccountSummaryReadModel account) =>
        new(
            account.AccountType,
            account.AccountId,
            account.UserId,
            account.DisplayName,
            account.Email,
            account.PhoneNumber,
            account.Status,
            account.RejectionReason,
            account.IsDeactivated,
            account.CreatedAtUtc,
            account.UpdatedAtUtc);

    public static string ToStatusString(Enum status) =>
        status.ToString().ToLowerInvariant();

    public static string ToAccountTypeRouteValue(this AdminAccountType accountType) =>
        accountType switch
        {
            AdminAccountType.Doctor => "doctors",
            AdminAccountType.Pharmacy => "pharmacies",
            AdminAccountType.LabPartner => "lab-partners",
            _ => throw new ArgumentOutOfRangeException(nameof(accountType))
        };

    public static bool TryParseAccountType(string? value, out AdminAccountType accountType)
    {
        switch (value?.Trim().ToLowerInvariant())
        {
            case "doctor":
            case "doctors":
                accountType = AdminAccountType.Doctor;
                return true;
            case "pharmacy":
            case "pharmacies":
                accountType = AdminAccountType.Pharmacy;
                return true;
            case "lab_partner":
            case "lab-partner":
            case "lab-partners":
            case "labpartner":
                accountType = AdminAccountType.LabPartner;
                return true;
            default:
                accountType = default;
                return false;
        }
    }
}
