using System.Text;
using FluentValidation.TestHelper;
using HealthPlatform.Application.Analytics;
using HealthPlatform.Application.DoctorDashboard;
using HealthPlatform.Application.DoctorDashboard.ExportDoctorAnalyticsReport;
using HealthPlatform.Application.Identity;
using HealthPlatform.Domain.Appointments;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.ValueObjects;
using HealthPlatform.Infrastructure.DoctorDashboard;
using HealthPlatform.Tests.Support;
using Microsoft.Extensions.Caching.Distributed;
using Moq;
using Xunit;

namespace HealthPlatform.Tests.Unit.DoctorDashboard;

public sealed class DoctorDashboardStalenessTests
{
    [Fact]
    public void Cache_ttl_does_not_exceed_five_minute_staleness_sla()
    {
        Assert.Equal(5, DoctorDashboardPolicies.MaxStalenessMinutes);
        Assert.Equal(TimeSpan.FromMinutes(5), DoctorDashboardPolicies.CacheTtl);
        Assert.True(DoctorDashboardPolicies.CacheTtl.TotalMinutes
            <= DoctorDashboardPolicies.MaxStalenessMinutes);
    }

    [Fact]
    public void Dashboard_fresh_until_is_exactly_max_staleness_after_generated_at()
    {
        var generatedAtUtc = new DateTime(2026, 8, 1, 12, 0, 0, DateTimeKind.Utc);
        var dto = new DoctorDashboardReadModel([], [], [], [], [])
            .ToDashboardDto(generatedAtUtc);

        Assert.Equal(generatedAtUtc, dto.GeneratedAtUtc);
        Assert.Equal(generatedAtUtc.AddMinutes(5), dto.FreshUntilUtc);
        Assert.True(dto.FreshUntilUtc - dto.GeneratedAtUtc
            <= TimeSpan.FromMinutes(DoctorDashboardPolicies.MaxStalenessMinutes));
    }

    [Fact]
    public async Task Redis_dashboard_cache_sets_absolute_expiration_to_max_staleness()
    {
        var doctorId = Guid.CreateVersion7();
        var dashboard = new DoctorDashboardDto(
            [],
            [],
            [],
            [],
            new DateTime(2026, 8, 1, 12, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 8, 1, 12, 5, 0, DateTimeKind.Utc));

        DistributedCacheEntryOptions? capturedOptions = null;
        var cache = new Mock<IDistributedCache>();
        cache
            .Setup(c => c.SetAsync(
                It.IsAny<string>(),
                It.IsAny<byte[]>(),
                It.IsAny<DistributedCacheEntryOptions>(),
                It.IsAny<CancellationToken>()))
            .Callback<string, byte[], DistributedCacheEntryOptions, CancellationToken>(
                (_, _, options, _) => capturedOptions = options)
            .Returns(Task.CompletedTask);

        var sut = new RedisDoctorDashboardCache(cache.Object);
        await sut.SetAsync(doctorId, dashboard, CancellationToken.None);

        Assert.NotNull(capturedOptions);
        Assert.Equal(
            TimeSpan.FromMinutes(DoctorDashboardPolicies.MaxStalenessMinutes),
            capturedOptions!.AbsoluteExpirationRelativeToNow);
    }
}

public sealed class DoctorRevenueAggregationTests
{
    [Fact]
    public void ToRevenueAnalyticsDto_aggregates_totals_by_period_and_consultation_type()
    {
        var dayOne = new DateTime(2026, 7, 10, 8, 0, 0, DateTimeKind.Utc);
        var dayTwo = new DateTime(2026, 7, 11, 9, 0, 0, DateTimeKind.Utc);
        var analytics = new DoctorRevenueAnalyticsReadModel(
        [
            new DoctorRevenuePaymentReadModel(dayOne, "USD", 5000, ConsultationType.General),
            new DoctorRevenuePaymentReadModel(dayOne, "USD", 2500, ConsultationType.Therapy),
            new DoctorRevenuePaymentReadModel(dayTwo, "USD", 5000, ConsultationType.General),
            new DoctorRevenuePaymentReadModel(dayTwo, "ZAR", 1200, ConsultationType.Therapy)
        ]);

        var result = analytics.ToRevenueAnalyticsDto(
            new DateOnly(2026, 7, 1),
            new DateOnly(2026, 7, 31));

        Assert.Equal(2, result.TotalEarnings.Count);
        Assert.Equal(12500, result.TotalEarnings.Single(row => row.Currency == "USD").TotalAmountMinorUnits);
        Assert.Equal(3, result.TotalEarnings.Single(row => row.Currency == "USD").CompletedPaymentCount);
        Assert.Equal(1200, result.TotalEarnings.Single(row => row.Currency == "ZAR").TotalAmountMinorUnits);

        Assert.Equal(7500, result.EarningsByPeriod
            .Single(row => row.PeriodDate == new DateOnly(2026, 7, 10) && row.Currency == "USD")
            .TotalAmountMinorUnits);
        Assert.Equal(10000, result.EarningsByConsultationType
            .Single(row => row.ConsultationType == "general" && row.Currency == "USD")
            .TotalAmountMinorUnits);
        Assert.Equal(2500, result.EarningsByConsultationType
            .Single(row => row.ConsultationType == "therapy" && row.Currency == "USD")
            .TotalAmountMinorUnits);
    }

    [Fact]
    public void ToRevenueAnalyticsDto_zero_data_returns_empty_aggregates()
    {
        var result = new DoctorRevenueAnalyticsReadModel([])
            .ToRevenueAnalyticsDto(new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31));

        Assert.Equal(new DateOnly(2026, 7, 1), result.From);
        Assert.Equal(new DateOnly(2026, 7, 31), result.To);
        Assert.Empty(result.TotalEarnings);
        Assert.Empty(result.EarningsByPeriod);
        Assert.Empty(result.EarningsByConsultationType);
    }
}

public sealed class DoctorPatientAnalyticsZeroDataTests
{
    [Fact]
    public void ToPatientAnalyticsDto_zero_data_returns_zero_active_and_empty_series()
    {
        var result = new DoctorPatientAnalyticsReadModel(0, [], [])
            .ToPatientAnalyticsDto(new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31));

        Assert.Equal(0, result.TotalActivePatients);
        Assert.Empty(result.NewPatientsByPeriod);
        Assert.Empty(result.ConsultationFrequency);
    }
}

public sealed class ExportDoctorAnalyticsReportQueryHandlerTests
{
    [Fact]
    public async Task Handle_exports_revenue_csv_with_expected_headers_and_rows()
    {
        var doctor = CreateDoctor();
        var from = new DateOnly(2026, 7, 1);
        var to = new DateOnly(2026, 7, 31);
        var currentUser = new Mock<ICurrentUserAccessor>();
        currentUser.SetupGet(c => c.UserId).Returns(doctor.UserId);

        var doctorRepository = new Mock<IDoctorRepository>();
        doctorRepository
            .Setup(r => r.GetByUserIdWithSlotsAsync(doctor.UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        var revenueDto = new DoctorRevenueAnalyticsReadModel(
        [
            new DoctorRevenuePaymentReadModel(
                new DateTime(2026, 7, 15, 10, 0, 0, DateTimeKind.Utc),
                "USD",
                5000,
                ConsultationType.General),
            new DoctorRevenuePaymentReadModel(
                new DateTime(2026, 7, 16, 11, 0, 0, DateTimeKind.Utc),
                "ZAR",
                1200,
                ConsultationType.Therapy)
        ]).ToRevenueAnalyticsDto(from, to);

        var analyticsClient = new Mock<IAnalyticsClient>();
        analyticsClient
            .Setup(c => c.GetDoctorRevenueAsync(
                doctor.Id,
                from,
                to,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(revenueDto);

        var handler = new ExportDoctorAnalyticsReportQueryHandler(
            currentUser.Object,
            doctorRepository.Object,
            analyticsClient.Object);

        var result = await handler.Handle(
            new ExportDoctorAnalyticsReportQuery(
                DoctorAnalyticsReportType.Revenue,
                from,
                to),
            CancellationToken.None);

        Assert.Equal("text/csv", result.ContentType);
        Assert.Equal("doctor-revenue-2026-07-01_2026-07-31.csv", result.FileName);

        var csv = Encoding.UTF8.GetString(result.Content).TrimStart('\uFEFF');
        Assert.Contains("period_date,currency,completed_payment_count,total_amount_minor_units", csv);
        Assert.Contains("2026-07-15,USD,1,5000", csv);
        Assert.Contains("2026-07-16,ZAR,1,1200", csv);
    }

    [Fact]
    public async Task Handle_exports_new_patients_csv()
    {
        var doctor = CreateDoctor();
        var from = new DateOnly(2026, 7, 1);
        var to = new DateOnly(2026, 7, 31);
        var currentUser = new Mock<ICurrentUserAccessor>();
        currentUser.SetupGet(c => c.UserId).Returns(doctor.UserId);

        var doctorRepository = new Mock<IDoctorRepository>();
        doctorRepository
            .Setup(r => r.GetByUserIdWithSlotsAsync(doctor.UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        var patientDto = new DoctorPatientAnalyticsReadModel(
            3,
            [new DoctorNewPatientsByPeriodReadModel(new DateOnly(2026, 7, 10), 2)],
            []).ToPatientAnalyticsDto(from, to);

        var analyticsClient = new Mock<IAnalyticsClient>();
        analyticsClient
            .Setup(c => c.GetDoctorPatientsAsync(
                doctor.Id,
                from,
                to,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(patientDto);

        var handler = new ExportDoctorAnalyticsReportQueryHandler(
            currentUser.Object,
            doctorRepository.Object,
            analyticsClient.Object);

        var result = await handler.Handle(
            new ExportDoctorAnalyticsReportQuery(
                DoctorAnalyticsReportType.NewPatients,
                from,
                to),
            CancellationToken.None);

        var csv = Encoding.UTF8.GetString(result.Content).TrimStart('\uFEFF');
        Assert.Equal("doctor-new-patients-2026-07-01_2026-07-31.csv", result.FileName);
        Assert.Contains("period_date,new_patient_count", csv);
        Assert.Contains("2026-07-10,2", csv);
    }

    private static Doctor CreateDoctor()
    {
        var doctorId = Guid.CreateVersion7();
        return Doctor.Register(
            doctorId,
            Guid.CreateVersion7(),
            "Dr. Export",
            $"LIC-{Guid.CreateVersion7():N}"[..12],
            "General Practice",
            8,
            "1 First St",
            new GeoPoint(-17.8, 31.0),
            50m,
            40m,
            null,
            $"doc-{Guid.CreateVersion7():N}@example.com",
            $"+26377{Random.Shared.Next(1000000, 9999999)}",
            null,
            null,
            [DoctorAvailabilitySlot.Create(
                doctorId,
                DayOfWeek.Monday,
                new TimeOnly(9, 0),
                new TimeOnly(12, 0),
                30,
                DoctorAppointmentType.Both)]);
    }
}

public sealed class ExportDoctorAnalyticsReportQueryValidatorTests
{
    private readonly ExportDoctorAnalyticsReportQueryValidator _validator = new();

    [Fact]
    public void Validate_accepts_valid_range()
    {
        var result = _validator.TestValidate(
            new ExportDoctorAnalyticsReportQuery(
                DoctorAnalyticsReportType.Revenue,
                new DateOnly(2026, 7, 1),
                new DateOnly(2026, 7, 31)));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_rejects_from_after_to()
    {
        var result = _validator.TestValidate(
            new ExportDoctorAnalyticsReportQuery(
                DoctorAnalyticsReportType.Revenue,
                new DateOnly(2026, 8, 1),
                new DateOnly(2026, 7, 1)));

        result.ShouldHaveValidationErrorFor(x => x);
    }

    [Fact]
    public void Validate_rejects_range_above_max_days()
    {
        var from = new DateOnly(2026, 1, 1);
        var to = from.AddDays(DoctorDashboardPolicies.MaxAnalyticsRangeDays);

        var result = _validator.TestValidate(
            new ExportDoctorAnalyticsReportQuery(DoctorAnalyticsReportType.NewPatients, from, to));

        result.ShouldHaveValidationErrorFor(x => x);
    }
}

public sealed class DoctorAnalyticsCsvSerializerTests
{
    [Fact]
    public void SerializeRevenueByConsultationType_escapes_commas_in_consultation_type()
    {
        var bytes = DoctorAnalyticsCsvSerializer.SerializeRevenueByConsultationType(
        [
            new DoctorConsultationTypeEarningsDto("general, follow-up", "USD", 2500, 1)
        ]);

        var csv = Encoding.UTF8.GetString(bytes).TrimStart('\uFEFF');
        Assert.Contains("\"general, follow-up\",USD,1,2500", csv);
    }

    [Fact]
    public void SerializeConsultationFrequency_writes_expected_format()
    {
        var bytes = DoctorAnalyticsCsvSerializer.SerializeConsultationFrequency(
        [
            new DoctorConsultationFrequencyDto(new DateOnly(2026, 7, 11), 3)
        ]);

        var csv = Encoding.UTF8.GetString(bytes).TrimStart('\uFEFF');
        Assert.StartsWith("period_date,consultation_count", csv);
        Assert.Contains("2026-07-11,3", csv);
    }
}
