using HealthPlatform.Application.Compliance;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace HealthPlatform.Infrastructure.Compliance;

/// <summary>
/// Validates deployment data residency settings. Production requires explicit database and
/// encryption-key regions; optional co-location enforcement keeps keys in the same region as data.
/// </summary>
public sealed class DataResidencyOptionsValidator(
    IHostEnvironment environment) : IValidateOptions<DataResidencyOptions>
{
    public const int MaxRegionLength = 64;
    public const int MaxProfileLength = 64;

    public ValidateOptionsResult Validate(string? name, DataResidencyOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var failures = new List<string>();

        if (string.IsNullOrWhiteSpace(options.ComplianceProfile))
        {
            failures.Add($"{DataResidencyOptions.SectionName}:ComplianceProfile is required.");
        }
        else if (options.ComplianceProfile.Trim().Length > MaxProfileLength)
        {
            failures.Add(
                $"{DataResidencyOptions.SectionName}:ComplianceProfile must be at most {MaxProfileLength} characters.");
        }

        var databaseRegion = options.DatabaseRegion?.Trim() ?? string.Empty;
        var encryptionKeyRegion = options.EncryptionKeyRegion?.Trim() ?? string.Empty;
        var objectStorageRegion = options.ObjectStorageRegion?.Trim();

        if (environment.IsProduction())
        {
            if (string.IsNullOrWhiteSpace(databaseRegion)
                || string.Equals(databaseRegion, DataResidencyOptions.LocalDevelopmentRegion, StringComparison.OrdinalIgnoreCase))
            {
                failures.Add(
                    $"{DataResidencyOptions.SectionName}:DatabaseRegion must be set to a non-local production region.");
            }

            if (string.IsNullOrWhiteSpace(encryptionKeyRegion)
                || string.Equals(
                    encryptionKeyRegion,
                    DataResidencyOptions.LocalDevelopmentRegion,
                    StringComparison.OrdinalIgnoreCase))
            {
                failures.Add(
                    $"{DataResidencyOptions.SectionName}:EncryptionKeyRegion must be set to a non-local production region.");
            }
        }

        if (!string.IsNullOrWhiteSpace(databaseRegion) && databaseRegion.Length > MaxRegionLength)
        {
            failures.Add(
                $"{DataResidencyOptions.SectionName}:DatabaseRegion must be at most {MaxRegionLength} characters.");
        }

        if (!string.IsNullOrWhiteSpace(encryptionKeyRegion) && encryptionKeyRegion.Length > MaxRegionLength)
        {
            failures.Add(
                $"{DataResidencyOptions.SectionName}:EncryptionKeyRegion must be at most {MaxRegionLength} characters.");
        }

        if (!string.IsNullOrWhiteSpace(objectStorageRegion) && objectStorageRegion.Length > MaxRegionLength)
        {
            failures.Add(
                $"{DataResidencyOptions.SectionName}:ObjectStorageRegion must be at most {MaxRegionLength} characters.");
        }

        if (options.RequireCoLocatedEncryptionKeys
            && !string.IsNullOrWhiteSpace(databaseRegion)
            && !string.IsNullOrWhiteSpace(encryptionKeyRegion)
            && !string.Equals(databaseRegion, encryptionKeyRegion, StringComparison.OrdinalIgnoreCase))
        {
            failures.Add(
                $"{DataResidencyOptions.SectionName}: EncryptionKeyRegion '{encryptionKeyRegion}' must match DatabaseRegion '{databaseRegion}' when RequireCoLocatedEncryptionKeys is true.");
        }

        return failures.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(failures);
    }
}
