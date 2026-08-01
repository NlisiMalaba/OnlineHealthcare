using HealthPlatform.Application.Admin.LicenseVerifications;
using HealthPlatform.Domain.Identity;
using Microsoft.EntityFrameworkCore;

namespace HealthPlatform.Infrastructure.Persistence.Repositories;

public sealed class AdminLicenseVerificationQueueReadRepository(ApplicationDbContext db)
    : IAdminLicenseVerificationQueueReadRepository
{
    public async Task<(IReadOnlyList<PendingLicenseVerificationReadModel> Items, int TotalCount)> ListPendingAsync(
        int page,
        int pageSize,
        CancellationToken ct)
    {
        var query =
            from queueItem in db.LicenseVerificationQueue.AsNoTracking()
            join doctor in db.Doctors.AsNoTracking() on queueItem.DoctorId equals doctor.Id
            where !queueItem.IsCompleted
                  && doctor.VerificationStatus == DoctorVerificationStatus.Pending
            orderby queueItem.QueuedAtUtc, queueItem.Id
            select new PendingLicenseVerificationReadModel(
                queueItem.Id,
                doctor.Id,
                doctor.UserId,
                doctor.FullName,
                doctor.LicenseNumber,
                doctor.Specialty,
                doctor.YearsOfExperience,
                doctor.Email,
                doctor.PhoneNumber,
                doctor.ClinicAddress,
                doctor.CredentialsStorageKey,
                doctor.VerificationStatus.ToString().ToLowerInvariant(),
                queueItem.QueuedAtUtc,
                doctor.CreatedAtUtc);

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }
}
