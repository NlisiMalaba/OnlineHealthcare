using HealthPlatform.Domain.Events;

namespace HealthPlatform.Domain.Identity.Events;

public sealed record LabPartnerRegisteredDomainEvent(
    Guid LabPartnerId,
    Guid UserId,
    string Name,
    string Code) : DomainEvent;

public sealed record LabPartnerAccountSuspendedDomainEvent(
    Guid LabPartnerId,
    Guid UserId,
    string Name) : DomainEvent;

public sealed record LabPartnerAccountApprovedDomainEvent(
    Guid LabPartnerId,
    Guid UserId,
    string Name) : DomainEvent;

public sealed record LabPartnerAccountDeactivatedDomainEvent(
    Guid LabPartnerId,
    Guid UserId,
    string Name) : DomainEvent;
