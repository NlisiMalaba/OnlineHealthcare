using HealthPlatform.Application.Identity;
using HealthPlatform.Domain.Identity;
using Microsoft.EntityFrameworkCore;

namespace HealthPlatform.Infrastructure.Persistence.Repositories;

public sealed class LabPartnerRepository(ApplicationDbContext db) : ILabPartnerRepository
{
    public Task<LabPartner?> GetByIdAsync(Guid labPartnerId, CancellationToken ct) =>
        db.LabPartners.SingleOrDefaultAsync(p => p.Id == labPartnerId, ct);

    public Task<LabPartner?> GetByIdIncludingDeletedAsync(Guid labPartnerId, CancellationToken ct) =>
        db.LabPartners
            .IgnoreQueryFilters()
            .SingleOrDefaultAsync(p => p.Id == labPartnerId, ct);

    public async Task AddAsync(LabPartner labPartner, CancellationToken ct)
    {
        await db.LabPartners.AddAsync(labPartner, ct);
        await db.SaveChangesAsync(ct);
    }

    public Task UpdateAsync(LabPartner labPartner, CancellationToken ct) =>
        db.SaveChangesAsync(ct);
}
