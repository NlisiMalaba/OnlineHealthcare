using HealthPlatform.API.Hubs;
using HealthPlatform.Application.EmergencyResponse;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;

namespace HealthPlatform.API.Realtime;

public sealed class SignalREmergencySosLocationBroadcaster(IHubContext<EmergencySosHub> hubContext)
    : IEmergencySosLocationBroadcaster
{
    public Task BroadcastLocationAsync(
        Guid alertId,
        Guid patientId,
        double latitude,
        double longitude,
        DateTime recordedAtUtc,
        CancellationToken ct)
    {
        var update = new EmergencySosLocationUpdatedDto(
            alertId,
            patientId,
            latitude,
            longitude,
            recordedAtUtc);

        return hubContext.Clients
            .Group(EmergencySosGroupNames.ForAlert(alertId))
            .SendAsync(EmergencySosHubEvents.LocationUpdated, update, ct);
    }
}

public static class EmergencySosRealtimeServiceCollectionExtensions
{
    public static IServiceCollection AddEmergencySosRealtime(this IServiceCollection services)
    {
        services.AddScoped<IEmergencySosLocationBroadcaster, SignalREmergencySosLocationBroadcaster>();
        return services;
    }
}
