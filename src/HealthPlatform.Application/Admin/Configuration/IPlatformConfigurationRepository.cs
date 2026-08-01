using HealthPlatform.Domain.Admin;

namespace HealthPlatform.Application.Admin.Configuration;

public interface IPlatformConfigurationRepository
{
    Task<PlatformConfiguration?> GetAsync(CancellationToken ct);

    Task AddAsync(PlatformConfiguration configuration, CancellationToken ct);

    Task UpdateAsync(PlatformConfiguration configuration, CancellationToken ct);
}
