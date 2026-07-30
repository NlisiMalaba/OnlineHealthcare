using HealthPlatform.Domain.Events;

namespace HealthPlatform.Domain.Identity.Events;

public sealed record DoctorAccountSuspendedDomainEvent(
    Guid DoctorId,
    Guid UserId,
    string FullName) : DomainEvent;

public sealed record DoctorAccountApprovedDomainEvent(
    Guid DoctorId,
    Guid UserId,
    string FullName) : DomainEvent;

public sealed record DoctorAccountDeactivatedDomainEvent(
    Guid DoctorId,
    Guid UserId,
    string FullName) : DomainEvent;
