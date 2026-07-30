using HealthPlatform.Application.Admin.Dashboard;
using HealthPlatform.Application.Security;
using HealthPlatform.Domain.Payments;
using Microsoft.EntityFrameworkCore;

namespace HealthPlatform.Infrastructure.Persistence.Repositories;

public sealed class AdminDashboardRepository(ApplicationDbContext db) : IAdminDashboardRepository
{
    public async Task<AdminDashboardMetricsReadModel> GetMetricsAsync(
        DateOnly metricsDateUtc,
        CancellationToken ct)
    {
        var dayStart = metricsDateUtc.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var dayEnd = dayStart.AddDays(1);
        var dayStartOffset = new DateTimeOffset(dayStart);
        var dayEndOffset = new DateTimeOffset(dayEnd);

        var totalPatients = await db.Patients.AsNoTracking().CountAsync(ct);
        var totalDoctors = await db.Doctors.AsNoTracking().CountAsync(ct);
        var totalPharmacies = await db.Pharmacies.AsNoTracking().CountAsync(ct);

        var totalLabPartners = await (
                from userRole in db.UserRoles
                join role in db.Roles on userRole.RoleId equals role.Id
                where role.Name == ApplicationRoles.LabPartner
                select userRole.UserId)
            .Distinct()
            .CountAsync(ct);

        var dailyActiveUsers = await db.UserDeviceFingerprints
            .AsNoTracking()
            .Where(fingerprint => fingerprint.LastSeenAtUtc >= dayStartOffset
                && fingerprint.LastSeenAtUtc < dayEndOffset)
            .Select(fingerprint => fingerprint.UserId)
            .Distinct()
            .CountAsync(ct);

        var transactionVolumeRows = await db.Payments
            .AsNoTracking()
            .Where(payment => payment.Status == PaymentStatus.Completed
                && payment.CompletedAtUtc >= dayStart
                && payment.CompletedAtUtc < dayEnd)
            .GroupBy(payment => payment.Currency)
            .Select(group => new
            {
                Currency = group.Key,
                TotalAmountMinorUnits = group.Sum(payment => payment.AmountMinorUnits),
                CompletedTransactionCount = group.Count()
            })
            .OrderBy(volume => volume.Currency)
            .ToListAsync(ct);

        var transactionVolumes = transactionVolumeRows
            .Select(row => new AdminTransactionVolumeReadModel(
                row.Currency,
                row.TotalAmountMinorUnits,
                row.CompletedTransactionCount))
            .ToList();

        return new AdminDashboardMetricsReadModel(
            totalPatients,
            totalDoctors,
            totalPharmacies,
            totalLabPartners,
            dailyActiveUsers,
            transactionVolumes);
    }
}
