using HealthPlatform.Domain.Events;

namespace HealthPlatform.Domain.Identity.Events;

public sealed record PharmacyAccountSuspendedDomainEvent(
    Guid PharmacyId,
    Guid UserId,
    string Name) : DomainEvent;

public sealed record PharmacyAccountApprovedDomainEvent(
    Guid PharmacyId,
    Guid UserId,
    string Name) : DomainEvent;

public sealed record PharmacyAccountDeactivatedDomainEvent(
    Guid PharmacyId,
    Guid UserId,
    string Name) : DomainEvent;
