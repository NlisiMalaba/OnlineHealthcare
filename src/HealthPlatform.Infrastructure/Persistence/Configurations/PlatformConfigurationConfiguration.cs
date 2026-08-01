using System.Text.Json;
using HealthPlatform.Domain.Admin;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthPlatform.Infrastructure.Persistence.Configurations;

public sealed class PlatformConfigurationConfiguration : IEntityTypeConfiguration<PlatformConfiguration>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public void Configure(EntityTypeBuilder<PlatformConfiguration> builder)
    {
        builder.ToTable("platform_configurations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CreditBalanceWarningThresholdPercent).IsRequired();
        builder.Property(x => x.CreditDefaultRepaymentDueDays).IsRequired();
        builder.Property(x => x.InstalmentMinimumExpenseMinorUnits).IsRequired();
        builder.Property(x => x.InstalmentLateFeeMinorUnits).IsRequired();
        builder.Property(x => x.InstalmentMaxInstalments).IsRequired();
        builder.Property(x => x.InstalmentReminderLeadHours).IsRequired();
        builder.Property(x => x.InstalmentMissedPaymentGraceHours).IsRequired();
        builder.Property(x => x.EarlyCancellationWindowHours).IsRequired();
        builder.Property(x => x.DefaultLateCancellationRetentionPercent)
            .HasPrecision(5, 2)
            .IsRequired();

        builder.Property<List<string>>("_prohibitedContentTerms")
            .HasColumnName("ProhibitedContentTerms")
            .HasColumnType("text")
            .HasConversion(
                terms => JsonSerializer.Serialize(terms, JsonOptions),
                json => JsonSerializer.Deserialize<List<string>>(json, JsonOptions) ?? new List<string>())
            .Metadata.SetValueComparer(
                new ValueComparer<List<string>>(
                    (left, right) => (left ?? new List<string>()).SequenceEqual(right ?? new List<string>()),
                    terms => terms.Aggregate(0, (hash, term) => HashCode.Combine(hash, term.GetHashCode(StringComparison.Ordinal))),
                    terms => terms.ToList()));

        builder.Ignore(x => x.ProhibitedContentTerms);
    }
}
