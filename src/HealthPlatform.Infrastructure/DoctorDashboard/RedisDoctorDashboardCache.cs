using System.Text.Json;
using HealthPlatform.Application.DoctorDashboard;
using Microsoft.Extensions.Caching.Distributed;

namespace HealthPlatform.Infrastructure.DoctorDashboard;

public sealed class RedisDoctorDashboardCache(IDistributedCache cache) : IDoctorDashboardCache
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    public async Task<DoctorDashboardDto?> GetAsync(Guid doctorId, CancellationToken ct)
    {
        var payload = await cache.GetStringAsync(CreateCacheKey(doctorId), ct);
        if (string.IsNullOrWhiteSpace(payload))
        {
            return null;
        }

        return JsonSerializer.Deserialize<DoctorDashboardDto>(payload, SerializerOptions);
    }

    public Task SetAsync(Guid doctorId, DoctorDashboardDto dashboard, CancellationToken ct)
    {
        var payload = JsonSerializer.Serialize(dashboard, SerializerOptions);
        return cache.SetStringAsync(
            CreateCacheKey(doctorId),
            payload,
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = DoctorDashboardPolicies.CacheTtl
            },
            ct);
    }

    public Task InvalidateAsync(Guid doctorId, CancellationToken ct) =>
        cache.RemoveAsync(CreateCacheKey(doctorId), ct);

    private static string CreateCacheKey(Guid doctorId) => $"doctor:dashboard:{doctorId}";
}
