namespace HealthPlatform.Application.Audit;

/// <summary>
/// Schedules asynchronous shipping of an audit log to the centralized store without mutating
/// the append-only <c>audit_logs</c> table.
/// </summary>
public interface IAuditLogShippingScheduler
{
    void EnqueueShip(Guid auditLogId);
}
