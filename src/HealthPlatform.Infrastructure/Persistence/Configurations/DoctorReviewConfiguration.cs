using HealthPlatform.Domain.Ratings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthPlatform.Infrastructure.Persistence.Configurations;

public sealed class DoctorReviewConfiguration : IEntityTypeConfiguration<DoctorReview>
{
    public void Configure(EntityTypeBuilder<DoctorReview> builder)
    {
        builder.ToTable("doctor_reviews");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Rating)
            .IsRequired();

        builder.Property(x => x.ReviewText)
            .HasMaxLength(DoctorReviewPolicies.MaxReviewTextLength);

        builder.Property(x => x.DoctorPublicResponse)
            .HasMaxLength(DoctorReviewPolicies.MaxPublicResponseLength);

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(x => x.AppointmentId)
            .IsUnique();

        builder.HasIndex(x => x.DoctorId);
        builder.HasIndex(x => x.PatientId);
    }
}
