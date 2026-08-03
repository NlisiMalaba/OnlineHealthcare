using HealthPlatform.Domain.NextOfKin;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthPlatform.Infrastructure.Persistence.Configurations;

public sealed class EmergencyAlertConfiguration : IEntityTypeConfiguration<EmergencyAlert>
{
    public void Configure(EntityTypeBuilder<EmergencyAlert> builder)
    {
        builder.ToTable("emergency_alerts");

        builder.HasKey(alert => alert.Id);

        builder.Property(alert => alert.TriggerReason)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(alert => alert.TriggerSource)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(alert => alert.OverallStatus)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(alert => alert.RespondingParty)
            .HasMaxLength(200);

        builder.Property(alert => alert.Outcome)
            .HasMaxLength(500);

        builder.Ignore(alert => alert.HasLocation);
        builder.Ignore(alert => alert.IsResolved);
        builder.Ignore(alert => alert.ContactDeliveries);

        builder.HasIndex(alert => alert.PatientId);
        builder.HasIndex(alert => alert.TriggeredAtUtc);
        builder.HasIndex(alert => alert.ResolvedAtUtc);
    }
}
