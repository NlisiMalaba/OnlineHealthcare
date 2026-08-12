using Elastic.Clients.Elasticsearch;
using HealthPlatform.Application.Audit;
using HealthPlatform.Domain.Audit;
using HealthPlatform.Infrastructure.Search;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HealthPlatform.Infrastructure.Audit;

/// <summary>
/// Indexes audit log documents into Elasticsearch (ELK) for search and alerting.
/// Document id equals <see cref="AuditLog.Id"/> so re-ships are idempotent.
/// </summary>
public sealed class ElasticsearchAuditLogCentralStore(
    ElasticsearchClient client,
    IOptions<ElasticsearchOptions> options,
    ILogger<ElasticsearchAuditLogCentralStore> logger) : IAuditLogCentralStore
{
    public async Task ShipAsync(AuditLog auditLog, CancellationToken ct)
    {
        var document = AuditLogDocumentMapper.Map(auditLog);
        var response = await client.IndexAsync(
            document,
            index => index
                .Index(options.Value.AuditLogsIndex)
                .Id(auditLog.Id.ToString()),
            ct);

        if (!response.IsValidResponse)
        {
            logger.LogError(
                "Failed to ship audit log {AuditLogId} to central store: {Error}",
                auditLog.Id,
                response.ElasticsearchServerError?.Error.Reason ?? response.DebugInformation);
            throw new InvalidOperationException(
                $"Failed to ship audit log '{auditLog.Id}' to the central store.");
        }

        logger.LogDebug(
            "Shipped audit log {AuditLogId} action {Action} to index {Index}.",
            auditLog.Id,
            auditLog.Action,
            options.Value.AuditLogsIndex);
    }
}
