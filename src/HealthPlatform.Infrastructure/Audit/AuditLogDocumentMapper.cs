using HealthPlatform.Domain.Audit;
using HealthPlatform.Infrastructure.Search.Documents;

namespace HealthPlatform.Infrastructure.Audit;

internal static class AuditLogDocumentMapper
{
    public static AuditLogDocument Map(AuditLog auditLog) =>
        new()
        {
            Id = auditLog.Id.ToString(),
            ActorId = auditLog.ActorId.ToString(),
            ActorType = auditLog.ActorType.ToString().ToLowerInvariant(),
            Action = auditLog.Action,
            ResourceType = auditLog.ResourceType,
            ResourceId = auditLog.ResourceId.ToString(),
            IpAddress = auditLog.IpAddress,
            UserAgent = auditLog.UserAgent,
            TimestampUtc = auditLog.TimestampUtc,
            MetadataJson = auditLog.MetadataJson
        };
}
