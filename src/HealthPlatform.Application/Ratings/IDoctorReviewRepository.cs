using HealthPlatform.Domain.Ratings;

namespace HealthPlatform.Application.Ratings;

public interface IDoctorReviewRepository
{
    Task AddAsync(DoctorReview review, CancellationToken ct);

    Task<DoctorReview?> GetByAppointmentIdAsync(Guid appointmentId, CancellationToken ct);

    Task<DoctorReview?> GetByIdAsync(Guid reviewId, CancellationToken ct);

    Task UpdateAsync(DoctorReview review, CancellationToken ct);

    Task<IReadOnlyList<DoctorReview>> ListPublishedByDoctorIdAsync(Guid doctorId, CancellationToken ct);

    Task<DoctorPublishedRatingSummary> GetPublishedRatingSummaryAsync(Guid doctorId, CancellationToken ct);
}
