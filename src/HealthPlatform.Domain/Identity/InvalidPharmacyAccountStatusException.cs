namespace HealthPlatform.Domain.Identity;

public sealed class InvalidPharmacyAccountStatusException(PharmacyVerificationStatus currentStatus, string action)
    : Exception($"Pharmacy account cannot {action} from '{currentStatus}'.")
{
    public PharmacyVerificationStatus CurrentStatus { get; } = currentStatus;

    public string Action { get; } = action;
}
