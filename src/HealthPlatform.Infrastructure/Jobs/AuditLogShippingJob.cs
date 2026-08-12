using Hangfire;
using HealthPlatform.Application.Audit;
using Microsoft.Extensions.Logging;

namespace HealthPlatform.Infrastructure.Jobs;

/// <summary>
/// Ships audit logs to the centralized ELK store. Immediate ship by id plus a recurring
/// backfill window for at-least-once delivery without mutating append-only <c>audit_logs</c>.
/// </summary>
public sealed class AuditLogShippingJob(
    IAuditLogRepository auditLogRepository,
    IAuditLogCentralStore centralStore,
    ILogger<AuditLogShippingJob> logger)
{
    /// <summary>Default lookback for the recurring safety-net ship (idempotent by document id).</summary>
    public static readonly TimeSpan RecurringLookback = TimeSpan.FromMinutes(30);

    public const int RecurringBatchSize = 500;

    [AutomaticRetry(Attempts = 3)]
    public async Task ShipAsync(Guid auditLogId, CancellationToken ct = default)
    {
        var auditLog = await auditLogRepository.GetByIdAsync(auditLogId, ct);
        if (auditLog is null)
        {
            logger.LogWarning(
                "Audit log {AuditLogId} not found for central store shipping.",
                auditLogId);
            return;
        }

        await centralStore.ShipAsync(auditLog, ct);
    }

    public void Ship(Guid auditLogId) =>
        ShipAsync(auditLogId, CancellationToken.None).GetAwaiter().GetResult();

    public async Task RunAsync(CancellationToken ct = default)
    {
        var sinceUtc = DateTime.UtcNow.Subtract(RecurringLookback);
        var logs = await auditLogRepository.ListSinceAsync(sinceUtc, RecurringBatchSize, ct);
        if (logs.Count == 0)
        {
            logger.LogDebug("Audit log shipping tick — nothing to ship.");
            return;
        }

        var shipped = 0;
        foreach (var auditLog in logs)
        {
            await centralStore.ShipAsync(auditLog, ct);
            shipped++;
        }

        logger.LogInformation(
            "Shipped {Count} audit log(s) to the central store (lookback {LookbackMinutes}m).",
            shipped,
            RecurringLookback.TotalMinutes);
    }

    public void Run() => RunAsync(CancellationToken.None).GetAwaiter().GetResult();
}
