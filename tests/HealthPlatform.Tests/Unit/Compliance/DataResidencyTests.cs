using HealthPlatform.Application.Compliance;
using HealthPlatform.Infrastructure.Compliance;
using HealthPlatform.Infrastructure.Security;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Xunit;

namespace HealthPlatform.Tests.Unit.Compliance;

public sealed class DataResidencyOptionsValidatorTests
{
    [Fact]
    public void Validate_allows_local_regions_outside_production()
    {
        var validator = new DataResidencyOptionsValidator(new TestHostEnvironment { EnvironmentName = Environments.Development });
        var options = new DataResidencyOptions
        {
            ComplianceProfile = "ZW-MVP",
            DatabaseRegion = "local",
            EncryptionKeyRegion = "local",
            RequireCoLocatedEncryptionKeys = true
        };

        var result = validator.Validate(null, options);

        Assert.True(result.Succeeded);
    }

    [Fact]
    public void Validate_requires_non_local_regions_in_production()
    {
        var validator = new DataResidencyOptionsValidator(new TestHostEnvironment { EnvironmentName = Environments.Production });
        var options = new DataResidencyOptions
        {
            ComplianceProfile = "ZW-MVP",
            DatabaseRegion = "local",
            EncryptionKeyRegion = "local"
        };

        var result = validator.Validate(null, options);

        Assert.False(result.Succeeded);
        Assert.Contains(result.Failures!, f => f.Contains("DatabaseRegion", StringComparison.Ordinal));
        Assert.Contains(result.Failures!, f => f.Contains("EncryptionKeyRegion", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_enforces_colocated_encryption_keys_when_required()
    {
        var validator = new DataResidencyOptionsValidator(new TestHostEnvironment { EnvironmentName = Environments.Production });
        var options = new DataResidencyOptions
        {
            ComplianceProfile = "EU-GDPR",
            DatabaseRegion = "eu-west-1",
            EncryptionKeyRegion = "eu-central-1",
            RequireCoLocatedEncryptionKeys = true
        };

        var result = validator.Validate(null, options);

        Assert.False(result.Succeeded);
        Assert.Contains(result.Failures!, f => f.Contains("must match DatabaseRegion", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_allows_distinct_regions_when_colocation_not_required()
    {
        var validator = new DataResidencyOptionsValidator(new TestHostEnvironment { EnvironmentName = Environments.Production });
        var options = new DataResidencyOptions
        {
            ComplianceProfile = "HIPAA-US",
            DatabaseRegion = "us-east-1",
            EncryptionKeyRegion = "us-west-2",
            RequireCoLocatedEncryptionKeys = false
        };

        var result = validator.Validate(null, options);

        Assert.True(result.Succeeded);
    }

    private sealed class TestHostEnvironment : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Development;

        public string ApplicationName { get; set; } = "HealthPlatform.Tests";

        public string ContentRootPath { get; set; } = ".";

        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}

public sealed class AtRestEncryptionKeyRegionValidatorTests
{
    [Fact]
    public void Validate_fails_when_key_region_mismatches_data_residency()
    {
        var residency = Options.Create(new DataResidencyOptions
        {
            EncryptionKeyRegion = "af-south-1"
        });
        var validator = new AtRestEncryptionKeyRegionValidator(residency);
        var encryption = new Aes256AtRestEncryptionOptions
        {
            KeyRegion = "eu-west-1"
        };

        var result = validator.Validate(null, encryption);

        Assert.False(result.Succeeded);
    }

    [Fact]
    public void Validate_succeeds_when_regions_align()
    {
        var residency = Options.Create(new DataResidencyOptions
        {
            EncryptionKeyRegion = "af-south-1"
        });
        var validator = new AtRestEncryptionKeyRegionValidator(residency);
        var encryption = new Aes256AtRestEncryptionOptions
        {
            KeyRegion = "af-south-1"
        };

        var result = validator.Validate(null, encryption);

        Assert.True(result.Succeeded);
    }
}

public sealed class DataResidencyAccessorTests
{
    [Fact]
    public void Current_reports_resolved_object_storage_and_colocation()
    {
        var options = Options.Create(new DataResidencyOptions
        {
            ComplianceProfile = "ZW-MVP",
            DatabaseRegion = "af-south-1",
            EncryptionKeyRegion = "af-south-1",
            ObjectStorageRegion = null,
            RequireCoLocatedEncryptionKeys = true
        });
        var accessor = new DataResidencyAccessor(options);

        var snapshot = accessor.Current;

        Assert.Equal("ZW-MVP", snapshot.ComplianceProfile);
        Assert.Equal("af-south-1", snapshot.DatabaseRegion);
        Assert.Equal("af-south-1", snapshot.EncryptionKeyRegion);
        Assert.Equal("af-south-1", snapshot.ObjectStorageRegion);
        Assert.True(snapshot.IsEncryptionKeyCoLocatedWithDatabase);
    }
}

public sealed class GetDataResidencyQueryHandlerTests
{
    [Fact]
    public async Task Handle_maps_snapshot_to_dto()
    {
        var accessor = new DataResidencyAccessor(Options.Create(new DataResidencyOptions
        {
            ComplianceProfile = "ZW-MVP",
            DatabaseRegion = "af-south-1",
            EncryptionKeyRegion = "af-south-1",
            ObjectStorageRegion = "af-south-1",
            RequireCoLocatedEncryptionKeys = true
        }));
        var handler = new HealthPlatform.Application.Compliance.GetDataResidency.GetDataResidencyQueryHandler(accessor);

        var dto = await handler.Handle(
            new HealthPlatform.Application.Compliance.GetDataResidency.GetDataResidencyQuery(),
            CancellationToken.None);

        Assert.Equal("af-south-1", dto.DatabaseRegion);
        Assert.Equal("af-south-1", dto.EncryptionKeyRegion);
        Assert.True(dto.IsEncryptionKeyCoLocatedWithDatabase);
    }
}
