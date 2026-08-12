using HealthPlatform.Application.Compliance;
using HealthPlatform.Infrastructure.Compliance;
using HealthPlatform.Infrastructure.MongoDb;
using HealthPlatform.Infrastructure.Security;
using HealthPlatform.Infrastructure.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace HealthPlatform.Infrastructure;

internal static class DataResidencyServiceCollectionExtensions
{
    public static IServiceCollection AddDataResidency(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton<IValidateOptions<DataResidencyOptions>, DataResidencyOptionsValidator>();
        services.AddOptions<DataResidencyOptions>()
            .Bind(configuration.GetSection(DataResidencyOptions.SectionName))
            .PostConfigure(options =>
            {
                if (string.IsNullOrWhiteSpace(options.DatabaseRegion))
                {
                    options.DatabaseRegion = DataResidencyOptions.LocalDevelopmentRegion;
                }

                if (string.IsNullOrWhiteSpace(options.EncryptionKeyRegion))
                {
                    options.EncryptionKeyRegion = options.DatabaseRegion;
                }

                if (string.IsNullOrWhiteSpace(options.ComplianceProfile))
                {
                    options.ComplianceProfile = DataResidencyOptions.DefaultComplianceProfile;
                }
            })
            .ValidateOnStart();

        services.AddSingleton<IValidateOptions<Aes256AtRestEncryptionOptions>, AtRestEncryptionKeyRegionValidator>();
        services.AddOptions<Aes256AtRestEncryptionOptions>()
            .Bind(configuration.GetSection(Aes256AtRestEncryptionOptions.SectionName))
            .PostConfigure<IOptions<DataResidencyOptions>>((encryption, residency) =>
            {
                if (string.IsNullOrWhiteSpace(encryption.KeyRegion)
                    && !string.IsNullOrWhiteSpace(residency.Value.EncryptionKeyRegion))
                {
                    encryption.KeyRegion = residency.Value.EncryptionKeyRegion;
                }
            })
            .ValidateOnStart();

        services.PostConfigure<StorageOptions>(storage =>
        {
            var residency = configuration.GetSection(DataResidencyOptions.SectionName).Get<DataResidencyOptions>();
            if (residency is null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(storage.Region)
                && !string.IsNullOrWhiteSpace(residency.ResolvedObjectStorageRegion))
            {
                storage.Region = residency.ResolvedObjectStorageRegion;
            }
        });

        services.PostConfigure<MongoDbOptions>(mongo =>
        {
            var residency = configuration.GetSection(DataResidencyOptions.SectionName).Get<DataResidencyOptions>();
            if (residency is null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(mongo.Region)
                && !string.IsNullOrWhiteSpace(residency.DatabaseRegion))
            {
                mongo.Region = residency.DatabaseRegion;
            }
        });

        services.AddSingleton<IDataResidencyAccessor, DataResidencyAccessor>();
        services.AddHealthChecks()
            .AddCheck<DataResidencyHealthCheck>("data_residency", tags: ["ready", "compliance"]);

        return services;
    }
}
