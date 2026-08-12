namespace HealthPlatform.Application.Compliance;

public sealed record DataResidencySnapshot(
    string ComplianceProfile,
    string DatabaseRegion,
    string EncryptionKeyRegion,
    string ObjectStorageRegion,
    bool RequireCoLocatedEncryptionKeys,
    bool IsEncryptionKeyCoLocatedWithDatabase);

/// <summary>
/// Read-only view of the deployment's configured data residency (databases + encryption keys).
/// </summary>
public interface IDataResidencyAccessor
{
    DataResidencySnapshot Current { get; }
}
