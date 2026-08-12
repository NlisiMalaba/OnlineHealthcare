using HealthPlatform.Application.Audit;
using HealthPlatform.Domain.Audit;

namespace HealthPlatform.Tests.Support;

public sealed class CapturingAuditLogCentralStore : IAuditLogCentralStore
{
    public List<AuditLog> Shipped { get; } = [];

    public Task ShipAsync(AuditLog auditLog, CancellationToken ct)
    {
        Shipped.Add(auditLog);
        return Task.CompletedTask;
    }
}
