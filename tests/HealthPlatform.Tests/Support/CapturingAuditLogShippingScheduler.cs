using HealthPlatform.Application.Audit;

namespace HealthPlatform.Tests.Support;

public sealed class CapturingAuditLogShippingScheduler : IAuditLogShippingScheduler
{
    public List<Guid> EnqueuedIds { get; } = [];

    public void EnqueueShip(Guid auditLogId) => EnqueuedIds.Add(auditLogId);
}
