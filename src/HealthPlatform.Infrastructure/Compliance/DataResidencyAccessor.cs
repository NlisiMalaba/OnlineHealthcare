using HealthPlatform.Application.Compliance;
using Microsoft.Extensions.Options;

namespace HealthPlatform.Infrastructure.Compliance;

public sealed class DataResidencyAccessor(IOptions<DataResidencyOptions> options) : IDataResidencyAccessor
{
    public DataResidencySnapshot Current
    {
        get
        {
            var value = options.Value;
            var databaseRegion = value.DatabaseRegion.Trim();
            var encryptionKeyRegion = value.EncryptionKeyRegion.Trim();
            return new DataResidencySnapshot(
                value.ComplianceProfile.Trim(),
                databaseRegion,
                encryptionKeyRegion,
                value.ResolvedObjectStorageRegion,
                value.RequireCoLocatedEncryptionKeys,
                string.Equals(databaseRegion, encryptionKeyRegion, StringComparison.OrdinalIgnoreCase));
        }
    }
}
