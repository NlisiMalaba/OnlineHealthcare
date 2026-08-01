using HealthPlatform.Application.Admin.Disputes;
using HealthPlatform.Domain.Disputes;
using Microsoft.EntityFrameworkCore;

namespace HealthPlatform.Infrastructure.Persistence.Repositories;

public sealed class DisputeRepository(ApplicationDbContext db) : IDisputeRepository
{
    public async Task AddAsync(Dispute dispute, CancellationToken ct)
    {
        await db.Disputes.AddAsync(dispute, ct);
        await db.SaveChangesAsync(ct);
    }

    public Task<Dispute?> GetByIdAsync(Guid disputeId, CancellationToken ct) =>
        db.Disputes.SingleOrDefaultAsync(d => d.Id == disputeId, ct);

    public Task UpdateAsync(Dispute dispute, CancellationToken ct) =>
        db.SaveChangesAsync(ct);
}
