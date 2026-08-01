using MediatR;

namespace HealthPlatform.Application.Admin.Configuration.GetPlatformConfiguration;

public sealed class GetPlatformConfigurationQueryHandler(IPlatformConfigurationProvider configurationProvider)
    : IRequestHandler<GetPlatformConfigurationQuery, PlatformConfigurationDto>
{
    public Task<PlatformConfigurationDto> Handle(
        GetPlatformConfigurationQuery request,
        CancellationToken ct) =>
        configurationProvider.GetAsync(ct);
}
