namespace HealthPlatform.Application.Admin.Disputes;

public sealed record DisputeReadModel(
    Guid DisputeId,
    Guid ReporterUserId,
    string ReporterPartyType,
    Guid RespondentUserId,
    string RespondentPartyType,
    string Subject,
    string Description,
    string? ResolutionNotes,
    string Status,
    DateTime? ClosedAtUtc,
    Guid? ClosedByAdminUserId,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
