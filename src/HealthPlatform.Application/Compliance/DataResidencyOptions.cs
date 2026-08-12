namespace HealthPlatform.Application.Compliance;

/// <summary>
/// Per-deployment data residency settings for a platform operator.
/// Configured at deploy time (not via runtime admin PlatformConfiguration).
/// </summary>
public sealed class DataResidencyOptions
{
    public const string SectionName = "Compliance:DataResidency";

    public const string DefaultComplianceProfile = "ZW-MVP";

    public const string LocalDevelopmentRegion = "local";

    /// <summary>
    /// Operator compliance profile (e.g. ZW-MVP, EU-GDPR, HIPAA-US).
    /// </summary>
    public string ComplianceProfile { get; set; } = DefaultComplianceProfile;

    /// <summary>
    /// Cloud/region where primary databases (PostgreSQL, MongoDB) must reside
    /// (e.g. af-south-1, eu-west-1).
    /// </summary>
    public string DatabaseRegion { get; set; } = string.Empty;

    /// <summary>
    /// Cloud/region where at-rest encryption keys (KMS/HSM) must reside.
    /// </summary>
    public string EncryptionKeyRegion { get; set; } = string.Empty;

    /// <summary>
    /// Object storage (S3-compatible) region. When empty, defaults to <see cref="DatabaseRegion"/>.
    /// </summary>
    public string? ObjectStorageRegion { get; set; }

    /// <summary>
    /// When true, <see cref="DatabaseRegion"/> and <see cref="EncryptionKeyRegion"/> must match.
    /// </summary>
    public bool RequireCoLocatedEncryptionKeys { get; set; } = true;

    public string ResolvedObjectStorageRegion =>
        string.IsNullOrWhiteSpace(ObjectStorageRegion) ? DatabaseRegion : ObjectStorageRegion.Trim();
}
