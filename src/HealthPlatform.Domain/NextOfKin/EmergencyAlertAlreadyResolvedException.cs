namespace HealthPlatform.Domain.NextOfKin;

public sealed class EmergencyAlertAlreadyResolvedException(Guid alertId)
    : Exception($"Emergency alert '{alertId}' has already been resolved.")
{
    public Guid AlertId { get; } = alertId;
}
