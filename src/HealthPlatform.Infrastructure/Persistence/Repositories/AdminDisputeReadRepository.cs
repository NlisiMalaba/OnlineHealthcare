using HealthPlatform.Application.Admin.Disputes;
using HealthPlatform.Domain.Disputes;
using Microsoft.EntityFrameworkCore;

namespace HealthPlatform.Infrastructure.Persistence.Repositories;

public sealed class AdminDisputeReadRepository(ApplicationDbContext db) : IAdminDisputeReadRepository
{
    public async Task<(IReadOnlyList<DisputeReadModel> Items, int TotalCount)> ListAsync(
        string? status,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        var query = db.Disputes.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(status)
            && Enum.TryParse<DisputeStatus>(status.Trim(), ignoreCase: true, out var parsed))
        {
            query = query.Where(d => d.Status == parsed);
        }

        var totalCount = await query.CountAsync(ct);
        var disputes = await query
            .OrderByDescending(d => d.CreatedAtUtc)
            .ThenBy(d => d.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var items = disputes.Select(Map).ToList();
        return (items, totalCount);
    }

    public async Task<DisputeReadModel?> GetAsync(Guid disputeId, CancellationToken ct)
    {
        var dispute = await db.Disputes.AsNoTracking()
            .SingleOrDefaultAsync(d => d.Id == disputeId, ct);

        return dispute is null ? null : Map(dispute);
    }

    private static DisputeReadModel Map(Dispute dispute) =>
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
