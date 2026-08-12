using HealthPlatform.Domain.Audit;

namespace HealthPlatform.Application.Audit;

/// <summary>
/// Ships immutable audit log records to the centralized search/alerting store (ELK).
/// Implementations must be idempotent for a given <see cref="AuditLog.Id"/>.
/// </summary>
public interface IAuditLogCentralStore
{
    Task ShipAsync(AuditLog auditLog, CancellationToken ct);
}
