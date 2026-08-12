namespace HealthPlatform.Infrastructure.Search.Documents;

public sealed class AuditLogDocument
{
    public required string Id { get; init; }

    public required string ActorId { get; init; }

    public required string ActorType { get; init; }

    public required string Action { get; init; }

    public required string ResourceType { get; init; }

    public required string ResourceId { get; init; }

    public string? IpAddress { get; init; }

    public string? UserAgent { get; init; }

    public required DateTime TimestampUtc { get; init; }

    public string? MetadataJson { get; init; }
}
