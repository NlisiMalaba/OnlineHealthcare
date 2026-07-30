namespace HealthPlatform.Domain.Identity;

public sealed class InvalidLabPartnerAccountStatusException(LabPartnerVerificationStatus currentStatus, string action)
    : Exception($"Lab partner account cannot {action} from '{currentStatus}'.")
{
    public LabPartnerVerificationStatus CurrentStatus { get; } = currentStatus;

    public string Action { get; } = action;
}
