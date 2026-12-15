using HealthPlatform.Application.Search;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.ValueObjects;
using HealthPlatform.Infrastructure.Persistence;
using HealthPlatform.Infrastructure.Search;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Unit.Search;

public sealed class PostgresDoctorSearchServiceTests
{
    private const double PatientLatitude = -17.8252;
    private const double PatientLongitude = 31.0335;

    [Fact]
    public async Task SearchDoctors_orders_verified_in_radius_doctors_by_proximity()
    {
        await using var db = CreateContext();
        var nearer = CreateDoctor("Nearer Doctor", -17.8300, 31.0400, verified: true);
        var farther = CreateDoctor("Farther Doctor", -17.9500, 31.2000, verified: true);
        db.Doctors.AddRange(farther, nearer);
        await db.SaveChangesAsync();

        var page = await new PostgresDoctorSearchService(db).SearchDoctorsAsync(
            Criteria(PatientLatitude, PatientLongitude),
            CancellationToken.None);

        Assert.Equal(2, page.TotalCount);
        Assert.Equal([nearer.Id, farther.Id], page.Results.Select(result => result.DoctorId).ToArray());
        Assert.True(page.Results[0].DistanceKilometers < page.Results[1].DistanceKilometers);
    }

    [Fact]
    public async Task SearchDoctors_excludes_unverified_and_out_of_radius_doctors()
    {
        await using var db = CreateContext();
        var included = CreateDoctor("Included Doctor", -17.8300, 31.0400, verified: true);
        var unverified = CreateDoctor("Unverified Doctor", PatientLatitude, PatientLongitude, verified: false);
        var distant = CreateDoctor("Distant Doctor", PatientLatitude + 3d, PatientLongitude, verified: true);
        db.Doctors.AddRange(included, unverified, distant);
        await db.SaveChangesAsync();

        var page = await new PostgresDoctorSearchService(db).SearchDoctorsAsync(
            Criteria(PatientLatitude, PatientLongitude),
            CancellationToken.None);

        var match = Assert.Single(page.Results);
        Assert.Equal(included.Id, match.DoctorId);
        Assert.Equal(1, page.TotalCount);
    }

    [Fact]
    public async Task SearchDoctors_without_location_filters_by_fee_and_pages_by_rating()
    {
        await using var db = CreateContext();
        var highest = CreateDoctor("Bea Highest", -17.83, 31.04, verified: true, virtualFee: 120m, physicalFee: 200m, rating: 4.90m);
        var middle = CreateDoctor("Dan Middle", -17.84, 31.05, verified: true, virtualFee: 90m, physicalFee: 150m, rating: 4.10m);
        var lowest = CreateDoctor("Cara Lowest", -17.85, 31.06, verified: true, virtualFee: 110m, physicalFee: 155m, rating: 3.20m);
        var outsideFee = CreateDoctor("Ada Outside", -17.86, 31.07, verified: true, virtualFee: 40m, physicalFee: 400m, rating: 4.80m);
        var unverified = CreateDoctor("Eve Pending", -17.87, 31.08, verified: false, virtualFee: 120m, physicalFee: 120m, rating: 5.00m);
        db.Doctors.AddRange(highest, middle, lowest, outsideFee, unverified);
        await db.SaveChangesAsync();

        var service = new PostgresDoctorSearchService(db);
        var firstPage = await service.SearchDoctorsAsync(
            Criteria(minFee: 100m, maxFee: 160m, page: 1, pageSize: 1),
            CancellationToken.None);
        var secondPage = await service.SearchDoctorsAsync(
            Criteria(minFee: 100m, maxFee: 160m, page: 2, pageSize: 1),
            CancellationToken.None);

        Assert.Equal(3, firstPage.TotalCount);
        var first = Assert.Single(firstPage.Results);
        Assert.Equal(highest.Id, first.DoctorId);
        Assert.Null(first.DistanceKilometers);

        Assert.Equal(3, secondPage.TotalCount);
        var second = Assert.Single(secondPage.Results);
        Assert.Equal(middle.Id, second.DoctorId);
    }

    private static DoctorSearchCriteria Criteria(
        double? latitude = null,
        double? longitude = null,
        decimal? minFee = null,
        decimal? maxFee = null,
        int page = 1,
        int pageSize = 20) =>
        new(
            Specialty: null,
            MinRating: null,
            MinFee: minFee,
            MaxFee: maxFee,
            HasAvailability: null,
            PatientLatitude: latitude,
            PatientLongitude: longitude,
            Page: page,
            PageSize: pageSize);

    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;
        return new ApplicationDbContext(options);
    }

    private static Doctor CreateDoctor(
        string fullName,
        double latitude,
        double longitude,
        bool verified,
        decimal virtualFee = 25m,
        decimal physicalFee = 40m,
        decimal rating = 0m)
    {
        var doctorId = Guid.CreateVersion7();
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var doctor = Doctor.Register(
            doctorId,
            Guid.CreateVersion7(),
            fullName,
            $"HPCZ-{suffix}",
            "General Practice",
            5,
            "12 Samora Machel Ave, Harare",
            new GeoPoint(latitude, longitude),
            virtualFee,
            physicalFee,
            null,
            $"doctor-{suffix}@example.com",
            $"+2637{Random.Shared.Next(10_000_000, 99_999_999)}",
            null,
            null,
            [
                DoctorAvailabilitySlot.Create(
                    doctorId,
                    DayOfWeek.Monday,
                    new TimeOnly(8, 0),
                    new TimeOnly(12, 0),
                    30,
                    DoctorAppointmentType.Both)
            ]);

        if (verified)
        {
            doctor.VerifyLicense();
        }

        if (rating > 0)
        {
            doctor.ApplyRatingSummary(rating, 10);
        }

        doctor.ClearDomainEvents();
        return doctor;
    }
}
