using HealthPlatform.Application.Ratings;
using HealthPlatform.Domain.Ratings;
using Microsoft.EntityFrameworkCore;

namespace HealthPlatform.Infrastructure.Persistence.Repositories;

public sealed class DoctorReviewRepository(ApplicationDbContext db) : IDoctorReviewRepository
{
    public async Task AddAsync(DoctorReview review, CancellationToken ct)
    {
        await db.DoctorReviews.AddAsync(review, ct);
        await db.SaveChangesAsync(ct);
    }

    public Task<DoctorReview?> GetByAppointmentIdAsync(Guid appointmentId, CancellationToken ct) =>
        db.DoctorReviews.SingleOrDefaultAsync(x => x.AppointmentId == appointmentId, ct);

    public async Task<IReadOnlyList<DoctorReview>> ListPublishedByDoctorIdAsync(
        Guid doctorId,
        CancellationToken ct)
    {
        return await db.DoctorReviews
            .AsNoTracking()
            .Where(x => x.DoctorId == doctorId && x.Status == DoctorReviewStatus.Published)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(ct);
    }
}
