using HealthPlatform.Domain.SecondOpinions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Text.Json;

namespace HealthPlatform.Infrastructure.Persistence.Configurations;

public sealed class SecondOpinionConfiguration : IEntityTypeConfiguration<SecondOpinion>
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    public void Configure(EntityTypeBuilder<SecondOpinion> builder)
    {
        builder.ToTable("second_opinions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.DeclineReason)
            .HasMaxLength(1000);

        builder.Property(x => x.ClinicalNotes)
            .HasMaxLength(4000);

        builder.Property(x => x.ResponseEntryId)
            .HasMaxLength(200);

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        var sectionsConverter = new ValueConverter<IReadOnlyList<string>, string>(
            sections => JsonSerializer.Serialize(sections, SerializerOptions),
            value => JsonSerializer.Deserialize<string[]>(value, SerializerOptions) ?? Array.Empty<string>());

        builder.Property(x => x.SharedSections)
            .HasConversion(sectionsConverter)
            .HasColumnType("jsonb")
            .IsRequired();

        builder.HasIndex(x => x.PatientId);
        builder.HasIndex(x => x.ConsultingDoctorId);
        builder.HasIndex(x => new { x.PatientId, x.ConsultingDoctorId, x.Status });
    }
}
