using HealthPlatform.Domain.Events;

namespace HealthPlatform.Domain.Admin.Events;

public sealed record PlatformConfigurationUpdatedDomainEvent(
    Guid ConfigurationId,
    Guid UpdatedByAdminUserId,
    DateTime UpdatedAtUtc) : DomainEvent;
