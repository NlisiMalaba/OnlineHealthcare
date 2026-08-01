using HealthPlatform.Application.Admin.Configuration;
using HealthPlatform.Domain.Admin;
using Microsoft.EntityFrameworkCore;

namespace HealthPlatform.Infrastructure.Persistence.Repositories;

public sealed class PlatformConfigurationRepository(ApplicationDbContext db) : IPlatformConfigurationRepository
{
    public Task<PlatformConfiguration?> GetAsync(CancellationToken ct) =>
        db.PlatformConfigurations.SingleOrDefaultAsync(
            configuration => configuration.Id == PlatformConfiguration.SingletonId,
            ct);

    public async Task AddAsync(PlatformConfiguration configuration, CancellationToken ct)
    {
        await db.PlatformConfigurations.AddAsync(configuration, ct);
        await db.SaveChangesAsync(ct);
    }

    public Task UpdateAsync(PlatformConfiguration configuration, CancellationToken ct) =>
        db.SaveChangesAsync(ct);
}
