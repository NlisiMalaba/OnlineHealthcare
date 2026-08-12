using HealthPlatform.Domain.Audit;

namespace HealthPlatform.Application.Audit;

public interface IAuditLogRepository
{
    Task AppendAsync(AuditLog auditLog, CancellationToken ct);

    Task<AuditLog?> GetByIdAsync(Guid auditLogId, CancellationToken ct);

    Task<IReadOnlyList<AuditLog>> ListSinceAsync(DateTime sinceUtc, int take, CancellationToken ct);
}
