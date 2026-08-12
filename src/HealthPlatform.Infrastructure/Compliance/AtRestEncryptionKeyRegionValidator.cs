using HealthPlatform.Application.Compliance;
using HealthPlatform.Infrastructure.Security;
using Microsoft.Extensions.Options;

namespace HealthPlatform.Infrastructure.Compliance;

/// <summary>
/// Ensures <see cref="Aes256AtRestEncryptionOptions.KeyRegion"/> stays aligned with
/// <see cref="DataResidencyOptions.EncryptionKeyRegion"/> when both are set.
/// </summary>
public sealed class AtRestEncryptionKeyRegionValidator(
    IOptions<DataResidencyOptions> dataResidencyOptions) : IValidateOptions<Aes256AtRestEncryptionOptions>
{
    public ValidateOptionsResult Validate(string? name, Aes256AtRestEncryptionOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var residencyKeyRegion = dataResidencyOptions.Value.EncryptionKeyRegion?.Trim();
        var encryptionKeyRegion = options.KeyRegion?.Trim();

        if (string.IsNullOrWhiteSpace(residencyKeyRegion) || string.IsNullOrWhiteSpace(encryptionKeyRegion))
        {
            return ValidateOptionsResult.Success;
        }

        if (!string.Equals(residencyKeyRegion, encryptionKeyRegion, StringComparison.OrdinalIgnoreCase))
        {
            return ValidateOptionsResult.Fail(
                $"{Aes256AtRestEncryptionOptions.SectionName}:KeyRegion '{encryptionKeyRegion}' must match " +
                $"{DataResidencyOptions.SectionName}:EncryptionKeyRegion '{residencyKeyRegion}'.");
        }

        return ValidateOptionsResult.Success;
    }
}
