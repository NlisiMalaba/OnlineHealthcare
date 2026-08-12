using HealthPlatform.Application.Compliance;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

namespace HealthPlatform.Infrastructure.Compliance;

/// <summary>
/// Exposes configured database and encryption-key regions on the readiness probe.
/// </summary>
public sealed class DataResidencyHealthCheck(
    IOptions<DataResidencyOptions> options,
    IDataResidencyAccessor residencyAccessor) : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var snapshot = residencyAccessor.Current;
        var data = new Dictionary<string, object>
        {
            ["compliance_profile"] = snapshot.ComplianceProfile,
            ["database_region"] = snapshot.DatabaseRegion,
            ["encryption_key_region"] = snapshot.EncryptionKeyRegion,
            ["object_storage_region"] = snapshot.ObjectStorageRegion,
            ["require_colocated_encryption_keys"] = snapshot.RequireCoLocatedEncryptionKeys,
            ["encryption_key_colocated"] = snapshot.IsEncryptionKeyCoLocatedWithDatabase
        };

        if (string.IsNullOrWhiteSpace(options.Value.DatabaseRegion)
            || string.IsNullOrWhiteSpace(options.Value.EncryptionKeyRegion))
        {
            return Task.FromResult(HealthCheckResult.Degraded(
                "Data residency regions are not fully configured.",
                data: data));
        }

        return Task.FromResult(HealthCheckResult.Healthy(
            "Data residency configuration is present.",
            data: data));
    }
}
