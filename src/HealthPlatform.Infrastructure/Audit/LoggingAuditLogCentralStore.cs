using HealthPlatform.Application.Audit;
using HealthPlatform.Domain.Audit;
using Microsoft.Extensions.Logging;

namespace HealthPlatform.Infrastructure.Audit;

/// <summary>
/// Development / degraded fallback when Elasticsearch is not configured.
/// Logs a structured shipping event without PHI field values beyond opaque ids.
/// </summary>
public sealed class LoggingAuditLogCentralStore(ILogger<LoggingAuditLogCentralStore> logger)
    : IAuditLogCentralStore
{
    public Task ShipAsync(AuditLog auditLog, CancellationToken ct)
    {
        logger.LogInformation(
            "Audit log {AuditLogId} action {Action} resourceType {ResourceType} shipped to logging sink (Elasticsearch not configured).",
            auditLog.Id,
            auditLog.Action,
            auditLog.ResourceType);
        return Task.CompletedTask;
    }
}
