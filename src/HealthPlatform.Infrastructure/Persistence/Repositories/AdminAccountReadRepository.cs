using HealthPlatform.Application.Admin.Accounts;
using HealthPlatform.Domain.Identity;
using Microsoft.EntityFrameworkCore;

namespace HealthPlatform.Infrastructure.Persistence.Repositories;

public sealed class AdminAccountReadRepository(ApplicationDbContext db) : IAdminAccountReadRepository
{
    public async Task<(IReadOnlyList<AdminAccountSummaryReadModel> Items, int TotalCount)> ListAsync(
        AdminAccountType? accountType,
        string? status,
        bool includeDeactivated,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        var normalizedStatus = string.IsNullOrWhiteSpace(status)
            ? null
            : status.Trim().ToLowerInvariant();

        var accounts = new List<AdminAccountSummaryReadModel>();

        if (accountType is null or AdminAccountType.Doctor)
        {
            accounts.AddRange(await LoadDoctorsAsync(includeDeactivated || normalizedStatus == "deactivated", ct));
        }

        IEnumerable<AdminAccountSummaryReadModel> filtered = accounts;
        if (normalizedStatus is not null)
        {
            filtered = filtered.Where(account => account.Status == normalizedStatus);
        }
        else if (!includeDeactivated)
        {
            filtered = filtered.Where(account => !account.IsDeactivated);
        }

        var ordered = filtered
            .OrderByDescending(account => account.CreatedAtUtc)
            .ThenBy(account => account.AccountId)
            .ToList();

        var totalCount = ordered.Count;
        var pageItems = ordered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return (pageItems, totalCount);
    }

    public async Task<AdminAccountSummaryReadModel?> GetAsync(
        AdminAccountType accountType,
        Guid accountId,
        CancellationToken ct)
    {
        switch (accountType)
        {
            case AdminAccountType.Doctor:
            {
                var doctor = await db.Doctors.AsNoTracking()
                    .IgnoreQueryFilters()
                    .SingleOrDefaultAsync(entity => entity.Id == accountId, ct);
                return doctor is null ? null : MapDoctor(doctor);
            }
            default:
                return null;
        }
    }

    private async Task<List<AdminAccountSummaryReadModel>> LoadDoctorsAsync(
        bool includeDeactivated,
        CancellationToken ct)
    {
        var query = includeDeactivated
            ? db.Doctors.AsNoTracking().IgnoreQueryFilters()
            : db.Doctors.AsNoTracking();

        var doctors = await query.ToListAsync(ct);
        return doctors.Select(MapDoctor).ToList();
    }

    private static AdminAccountSummaryReadModel MapDoctor(Doctor doctor) =>
        new(
            AdminAccountType.Doctor,
            doctor.Id,
            doctor.UserId,
            doctor.FullName,
            doctor.Email,
            doctor.PhoneNumber,
            doctor.IsDeleted ? "deactivated" : AdminAccountMappings.ToStatusString(doctor.VerificationStatus),
            doctor.RejectionReason,
            doctor.IsDeleted,
            doctor.CreatedAtUtc,
            doctor.UpdatedAtUtc);
}
