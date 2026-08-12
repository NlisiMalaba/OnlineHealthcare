namespace HealthPlatform.Infrastructure.MongoDb;

public sealed class MongoDbOptions
{
    public const string SectionName = "MongoDb";

    public string? ConnectionString { get; set; }

    public string DatabaseName { get; set; } = "healthplatform";

    /// <summary>
    /// Declarative region where this MongoDB deployment resides (must match
    /// <c>Compliance:DataResidency:DatabaseRegion</c> for the operator).
    /// </summary>
    public string? Region { get; set; }
}
