using HealthPlatform.Application.Admin.Configuration;
using HealthPlatform.Domain.Admin;

namespace HealthPlatform.Infrastructure.Admin;

public sealed class PlatformConfigurationProvider(IPlatformConfigurationRepository configurationRepository)
    : IPlatformConfigurationProvider
{
    public async Task<PlatformConfigurationDto> GetAsync(CancellationToken ct)
    {
        var configuration = await configurationRepository.GetAsync(ct);
        if (configuration is null)
        {
            configuration = PlatformConfiguration.CreateDefault();
            await configurationRepository.AddAsync(configuration, ct);
        }

        return configuration.ToDto();
    }
}
