using HealthPlatform.Domain.Events;

namespace HealthPlatform.Domain.Disputes.Events;

public sealed record DisputeClosedDomainEvent(
    Guid DisputeId,
    Guid ReporterUserId,
    DisputePartyType ReporterPartyType,
    Guid RespondentUserId,
    DisputePartyType RespondentPartyType,
    Guid ClosedByAdminUserId,
    string? ResolutionNotes,
    DateTime ClosedAtUtc) : DomainEvent;
