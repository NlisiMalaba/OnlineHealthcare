namespace HealthPlatform.Domain.Disputes;

public sealed class DisputeClosureNotAllowedException(Guid disputeId, DisputeStatus status)
    : Exception($"Dispute '{disputeId}' cannot be closed when status is '{status}'.")
{
    public Guid DisputeId { get; } = disputeId;

    public DisputeStatus Status { get; } = status;
}
