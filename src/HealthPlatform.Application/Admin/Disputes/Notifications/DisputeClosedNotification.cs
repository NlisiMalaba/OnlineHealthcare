using MediatR;

namespace HealthPlatform.Application.Admin.Disputes.Notifications;

public sealed record DisputeClosedNotification(
    Guid DisputeId,
    Guid ReporterUserId,
    string ReporterPartyType,
    Guid RespondentUserId,
    string RespondentPartyType,
    Guid ClosedByAdminUserId,
    string? ResolutionNotes,
    DateTime ClosedAtUtc,
    DateTime OccurredAtUtc) : INotification;
