using HealthPlatform.Domain.Disputes;

namespace HealthPlatform.Application.Admin.Disputes;

internal static class DisputeMappings
{
    public static DisputeDto ToDto(this DisputeReadModel dispute) =>
        new(
            dispute.DisputeId,
            dispute.ReporterUserId,
            dispute.ReporterPartyType,
            dispute.RespondentUserId,
            dispute.RespondentPartyType,
            dispute.Subject,
            dispute.Description,
            dispute.ResolutionNotes,
            dispute.Status,
            dispute.ClosedAtUtc,
            dispute.ClosedByAdminUserId,
            dispute.CreatedAtUtc,
            dispute.UpdatedAtUtc);

    public static DisputeDto ToDto(this Dispute dispute) =>
        new(
            dispute.Id,
            dispute.ReporterUserId,
            dispute.ReporterPartyType.ToString().ToLowerInvariant(),
            dispute.RespondentUserId,
            dispute.RespondentPartyType.ToString().ToLowerInvariant(),
            dispute.Subject,
            dispute.Description,
            dispute.ResolutionNotes,
            dispute.Status.ToString().ToLowerInvariant(),
            dispute.ClosedAtUtc,
            dispute.ClosedByAdminUserId,
            dispute.CreatedAtUtc,
            dispute.UpdatedAtUtc);
}
