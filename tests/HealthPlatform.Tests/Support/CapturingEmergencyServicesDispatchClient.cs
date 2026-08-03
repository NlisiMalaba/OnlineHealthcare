using HealthPlatform.Application.EmergencyResponse;

namespace HealthPlatform.Tests.Support;

public sealed class CapturingEmergencyServicesDispatchClient : IEmergencyServicesDispatchClient
{
    public List<EmergencyServicesDispatchPayload> Calls { get; } = [];

    public Task DispatchAsync(EmergencyServicesDispatchPayload payload, CancellationToken ct)
    {
        Calls.Add(payload);
        return Task.CompletedTask;
    }
}
