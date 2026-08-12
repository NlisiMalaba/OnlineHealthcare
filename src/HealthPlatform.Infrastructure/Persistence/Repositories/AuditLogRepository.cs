using HealthPlatform.Application.Audit;
using HealthPlatform.Domain.Audit;
using HealthPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HealthPlatform.Infrastructure.Persistence.Repositories;

public sealed class AuditLogRepository(
    ApplicationDbContext db,
    IAuditLogShippingScheduler shippingScheduler) : IAuditLogRepository
{
    public async Task AppendAsync(AuditLog auditLog, CancellationToken ct)
    {
        await db.AuditLogs.AddAsync(auditLog, ct);
        await db.SaveChangesAsync(ct);
        shippingScheduler.EnqueueShip(auditLog.Id);
    }

    public Task<AuditLog?> GetByIdAsync(Guid auditLogId, CancellationToken ct) =>
        db.AuditLogs.AsNoTracking().FirstOrDefaultAsync(log => log.Id == auditLogId, ct);

    public async Task<IReadOnlyList<AuditLog>> ListSinceAsync(
        DateTime sinceUtc,
        int take,
        CancellationToken ct)
    {
        if (take <= 0)
        {
            return [];
        }

        return await db.AuditLogs
            .AsNoTracking()
            .Where(log => log.TimestampUtc >= sinceUtc)
            .OrderBy(log => log.TimestampUtc)
            .Take(take)
            .ToListAsync(ct);
    }
}
