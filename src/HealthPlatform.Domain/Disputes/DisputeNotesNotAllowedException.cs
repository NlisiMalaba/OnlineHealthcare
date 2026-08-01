namespace HealthPlatform.Domain.Disputes;

public sealed class DisputeNotesNotAllowedException(Guid disputeId, DisputeStatus status)
    : Exception($"Resolution notes cannot be added to dispute '{disputeId}' when status is '{status}'.")
{
    public Guid DisputeId { get; } = disputeId;

    public DisputeStatus Status { get; } = status;
}
