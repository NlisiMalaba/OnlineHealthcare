using HealthPlatform.Application.Search;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.ValueObjects;
using HealthPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HealthPlatform.Infrastructure.Search;

public sealed class PostgresDoctorSearchService(ApplicationDbContext db) : ISearchService
{
    private const double BoundingBoxRadiusKilometers = 200d;
    private const double KilometersPerDegreeLatitude = 111d;

    public Task UpsertDoctorAsync(Guid doctorId, CancellationToken ct) => Task.CompletedTask;

    public Task RemoveDoctorAsync(Guid doctorId, CancellationToken ct) => Task.CompletedTask;

    public async Task<DoctorSearchPageDto> SearchDoctorsAsync(DoctorSearchCriteria criteria, CancellationToken ct)
    {
        var query = ApplyFilters(db.Doctors.AsNoTracking(), criteria);
        var page = Math.Max(criteria.Page, 1);
        var pageSize = Math.Clamp(criteria.PageSize, 1, DoctorSearchOptions.MaxPageSize);

        if (criteria.PatientLatitude is { } latitude && criteria.PatientLongitude is { } longitude)
        {
            return await SearchByDistanceAsync(query, latitude, longitude, page, pageSize, ct);
        }

        return await SearchByRatingAsync(query, page, pageSize, ct);
    }

    private static IQueryable<Doctor> ApplyFilters(IQueryable<Doctor> query, DoctorSearchCriteria criteria)
    {
        query = query.Where(doctor => doctor.VerificationStatus == DoctorVerificationStatus.Verified);

        if (!string.IsNullOrWhiteSpace(criteria.Specialty))
        {
            var pattern = $"%{EscapeLike(criteria.Specialty.Trim())}%";
            query = query.Where(doctor => EF.Functions.ILike(doctor.Specialty, pattern));
        }

        if (criteria.MinRating is { } minRating)
        {
            var minimum = (decimal)minRating;
            query = query.Where(doctor => doctor.AverageRating >= minimum);
        }

        query = ApplyFeeFilter(query, criteria.MinFee, criteria.MaxFee);
        return ApplyAvailabilityFilter(query, criteria.HasAvailability);
    }

    private static IQueryable<Doctor> ApplyFeeFilter(
        IQueryable<Doctor> query,
        decimal? minFee,
        decimal? maxFee)
    {
        if (minFee is null && maxFee is null)
        {
            return query;
        }

        return query.Where(doctor =>
            ((minFee == null || doctor.VirtualFee >= minFee) && (maxFee == null || doctor.VirtualFee <= maxFee))
            || ((minFee == null || doctor.PhysicalFee >= minFee) && (maxFee == null || doctor.PhysicalFee <= maxFee)));
    }

    private static IQueryable<Doctor> ApplyAvailabilityFilter(IQueryable<Doctor> query, bool? hasAvailability)
    {
        if (hasAvailability is null)
        {
            return query;
        }

        return hasAvailability.Value
            ? query.Where(doctor => doctor.AvailabilitySlots.Any(slot => slot.IsActive))
            : query.Where(doctor => !doctor.AvailabilitySlots.Any(slot => slot.IsActive));
    }

    private static async Task<DoctorSearchPageDto> SearchByDistanceAsync(
        IQueryable<Doctor> query,
        double latitude,
        double longitude,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        var (minLat, maxLat, minLon, maxLon) = BoundingBox(latitude, longitude);
        var doctors = await query
            .Where(doctor =>
                doctor.ClinicLocation != null
                && doctor.ClinicLocation.Latitude >= minLat
                && doctor.ClinicLocation.Latitude <= maxLat
                && doctor.ClinicLocation.Longitude >= minLon
                && doctor.ClinicLocation.Longitude <= maxLon)
            .ToListAsync(ct);

        var ordered = RankByDistance(doctors, new GeoPoint(latitude, longitude));
        var pageItems = ordered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new DoctorSearchPageDto(pageItems, ordered.Count);
    }

    private static List<DoctorSearchMatchDto> RankByDistance(IReadOnlyList<Doctor> doctors, GeoPoint origin)
    {
        var ordered = new List<DoctorSearchMatchDto>(doctors.Count);
        foreach (var doctor in doctors)
        {
            if (doctor.ClinicLocation is not { } location)
            {
                continue;
            }

            ordered.Add(new DoctorSearchMatchDto(
                doctor.Id,
                doctor.FullName,
                doctor.Specialty,
                doctor.AverageRating,
                doctor.TotalReviews,
                doctor.VirtualFee,
                doctor.PhysicalFee,
                GeoDistanceCalculator.KilometersBetween(origin, location)));
        }

        ordered.Sort(static (left, right) =>
        {
            var byDistance = Nullable.Compare(left.DistanceKilometers, right.DistanceKilometers);
            return byDistance != 0
                ? byDistance
                : right.AverageRating.CompareTo(left.AverageRating);
        });

        return ordered;
    }

    private static async Task<DoctorSearchPageDto> SearchByRatingAsync(
        IQueryable<Doctor> query,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        var totalCount = await query.LongCountAsync(ct);
        var results = await query
            .OrderByDescending(doctor => doctor.AverageRating)
            .ThenBy(doctor => doctor.FullName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(doctor => new DoctorSearchMatchDto(
                doctor.Id,
                doctor.FullName,
                doctor.Specialty,
                doctor.AverageRating,
                doctor.TotalReviews,
                doctor.VirtualFee,
                doctor.PhysicalFee,
                null))
            .ToListAsync(ct);

        return new DoctorSearchPageDto(results, totalCount);
    }

    private static (double MinLat, double MaxLat, double MinLon, double MaxLon) BoundingBox(
        double latitude,
        double longitude)
    {
        var latDelta = BoundingBoxRadiusKilometers / KilometersPerDegreeLatitude;
        var cosLat = Math.Cos(latitude * Math.PI / 180d);
        var lonDelta = Math.Abs(cosLat) < 1e-6
            ? 180d
            : Math.Min(180d, BoundingBoxRadiusKilometers / (KilometersPerDegreeLatitude * Math.Abs(cosLat)));

        return (latitude - latDelta, latitude + latDelta, longitude - lonDelta, longitude + lonDelta);
    }

    private static string EscapeLike(string value) =>
        value.Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("%", "\\%", StringComparison.Ordinal)
            .Replace("_", "\\_", StringComparison.Ordinal);
}
