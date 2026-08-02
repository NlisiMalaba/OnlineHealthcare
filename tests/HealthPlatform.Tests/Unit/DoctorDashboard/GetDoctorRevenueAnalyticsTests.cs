using FluentValidation.TestHelper;
using HealthPlatform.Application.DoctorDashboard;
using HealthPlatform.Application.DoctorDashboard.GetDoctorRevenueAnalytics;
using HealthPlatform.Application.Identity;
using HealthPlatform.Domain.Appointments;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.ValueObjects;
using HealthPlatform.Tests.Support;
using Moq;
using Xunit;

namespace HealthPlatform.Tests.Unit.DoctorDashboard;

public sealed class GetDoctorRevenueAnalyticsQueryHandlerTests
{
    [Fact]
    public async Task Handle_aggregates_total_period_and_consultation_type_earnings()
    {
        var doctor = CreateDoctor();
        var dayOne = new DateTime(2026, 7, 10, 8, 0, 0, DateTimeKind.Utc);
        var dayTwo = new DateTime(2026, 7, 11, 9, 0, 0, DateTimeKind.Utc);

        var currentUser = new Mock<ICurrentUserAccessor>();
        currentUser.SetupGet(c => c.UserId).Returns(doctor.UserId);

        var doctorRepository = new Mock<IDoctorRepository>();
        doctorRepository
            .Setup(r => r.GetByUserIdWithSlotsAsync(doctor.UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        var revenueRepository = new Mock<IDoctorRevenueAnalyticsRepository>();
        revenueRepository
            .Setup(r => r.GetRevenueAnalyticsAsync(
                doctor.Id,
                new DateTime(2026, 7, 1, 0, 0, 0, DateTimeKind.Utc),
                new DateTime(2026, 8, 1, 0, 0, 0, DateTimeKind.Utc),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new DoctorRevenueAnalyticsReadModel(
            [
                new DoctorRevenuePaymentReadModel(dayOne, "USD", 5000, ConsultationType.General),
                new DoctorRevenuePaymentReadModel(dayOne, "USD", 2500, ConsultationType.Therapy),
                new DoctorRevenuePaymentReadModel(dayTwo, "USD", 5000, ConsultationType.General),
                new DoctorRevenuePaymentReadModel(dayTwo, "ZAR", 1200, ConsultationType.Therapy)
            ]));

        var handler = new GetDoctorRevenueAnalyticsQueryHandler(
            currentUser.Object,
            doctorRepository.Object,
            revenueRepository.Object,
            new FakeTimeProvider(new DateTime(2026, 8, 1, 12, 0, 0, DateTimeKind.Utc)));

        var result = await handler.Handle(
            new GetDoctorRevenueAnalyticsQuery(new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31)),
            CancellationToken.None);

        Assert.Equal(new DateOnly(2026, 7, 1), result.From);
        Assert.Equal(new DateOnly(2026, 7, 31), result.To);

        Assert.Equal(2, result.TotalEarnings.Count);
        Assert.Equal("USD", result.TotalEarnings[0].Currency);
        Assert.Equal(12500, result.TotalEarnings[0].TotalAmountMinorUnits);
        Assert.Equal(3, result.TotalEarnings[0].CompletedPaymentCount);
        Assert.Equal("ZAR", result.TotalEarnings[1].Currency);
        Assert.Equal(1200, result.TotalEarnings[1].TotalAmountMinorUnits);

        Assert.Equal(3, result.EarningsByPeriod.Count);
        Assert.Contains(
            result.EarningsByPeriod,
            row => row.PeriodDate == new DateOnly(2026, 7, 10)
                && row.Currency == "USD"
                && row.TotalAmountMinorUnits == 7500
                && row.CompletedPaymentCount == 2);

        Assert.Equal(3, result.EarningsByConsultationType.Count);
        Assert.Contains(
            result.EarningsByConsultationType,
            row => row.ConsultationType == "general"
                && row.Currency == "USD"
                && row.TotalAmountMinorUnits == 10000
                && row.CompletedPaymentCount == 2);
        Assert.Contains(
            result.EarningsByConsultationType,
            row => row.ConsultationType == "therapy"
                && row.Currency == "USD"
                && row.TotalAmountMinorUnits == 2500);
    }

    [Fact]
    public async Task Handle_defaults_range_to_last_thirty_days_ending_today_utc()
    {
        var doctor = CreateDoctor();
        var today = new DateOnly(2026, 8, 1);
        var expectedFrom = today.AddDays(-(DoctorDashboardPolicies.DefaultRevenueRangeDays - 1));

        var currentUser = new Mock<ICurrentUserAccessor>();
        currentUser.SetupGet(c => c.UserId).Returns(doctor.UserId);

        var doctorRepository = new Mock<IDoctorRepository>();
        doctorRepository
            .Setup(r => r.GetByUserIdWithSlotsAsync(doctor.UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        DateTime? capturedFrom = null;
        DateTime? capturedToExclusive = null;
        var revenueRepository = new Mock<IDoctorRevenueAnalyticsRepository>();
        revenueRepository
            .Setup(r => r.GetRevenueAnalyticsAsync(
                doctor.Id,
                It.IsAny<DateTime>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()))
            .Callback<Guid, DateTime, DateTime, CancellationToken>((_, from, toExclusive, _) =>
            {
                capturedFrom = from;
                capturedToExclusive = toExclusive;
            })
            .ReturnsAsync(new DoctorRevenueAnalyticsReadModel([]));

        var handler = new GetDoctorRevenueAnalyticsQueryHandler(
            currentUser.Object,
            doctorRepository.Object,
            revenueRepository.Object,
            new FakeTimeProvider(new DateTime(2026, 8, 1, 15, 0, 0, DateTimeKind.Utc)));

        var result = await handler.Handle(new GetDoctorRevenueAnalyticsQuery(), CancellationToken.None);

        Assert.Equal(expectedFrom, result.From);
        Assert.Equal(today, result.To);
        Assert.Equal(expectedFrom.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc), capturedFrom);
        Assert.Equal(today.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc), capturedToExclusive);
    }

    private static Doctor CreateDoctor()
    {
        var doctorId = Guid.CreateVersion7();
        return Doctor.Register(
            doctorId,
            Guid.CreateVersion7(),
            "Dr. Revenue",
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

public sealed class GetDoctorRevenueAnalyticsQueryValidatorTests
{
    private readonly GetDoctorRevenueAnalyticsQueryValidator _validator = new();

    [Fact]
    public void Validate_accepts_valid_range()
    {
        var result = _validator.TestValidate(
            new GetDoctorRevenueAnalyticsQuery(new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31)));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_rejects_from_after_to()
    {
        var result = _validator.TestValidate(
            new GetDoctorRevenueAnalyticsQuery(new DateOnly(2026, 8, 1), new DateOnly(2026, 7, 1)));

        result.ShouldHaveValidationErrorFor(x => x);
    }

    [Fact]
    public void Validate_rejects_range_exceeding_max_days()
    {
        var from = new DateOnly(2026, 1, 1);
        var to = from.AddDays(DoctorDashboardPolicies.MaxRevenueRangeDays);

        var result = _validator.TestValidate(new GetDoctorRevenueAnalyticsQuery(from, to));

        result.ShouldHaveValidationErrorFor(x => x);
    }
}
