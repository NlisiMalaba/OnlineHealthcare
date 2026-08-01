using HealthPlatform.Domain.Disputes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthPlatform.Infrastructure.Persistence.Configurations;

public sealed class DisputeConfiguration : IEntityTypeConfiguration<Dispute>
{
    public void Configure(EntityTypeBuilder<Dispute> builder)
    {
        builder.ToTable("disputes");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ReporterPartyType)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(x => x.RespondentPartyType)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(x => x.Subject)
            .HasMaxLength(Dispute.MaxSubjectLength)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(Dispute.MaxDescriptionLength)
            .IsRequired();

        builder.Property(x => x.ResolutionNotes)
            .HasMaxLength(Dispute.MaxResolutionNotesLength);

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.CreatedAtUtc);
        builder.HasIndex(x => new { x.ReporterUserId, x.RespondentUserId });
    }
}
