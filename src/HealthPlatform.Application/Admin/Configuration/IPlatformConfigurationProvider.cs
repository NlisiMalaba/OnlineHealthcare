namespace HealthPlatform.Application.Admin.Configuration;

/// <summary>
/// Resolves the live platform configuration (creates defaults on first access).
/// </summary>
public interface IPlatformConfigurationProvider
{
    Task<PlatformConfigurationDto> GetAsync(CancellationToken ct);
}
