using System.Text;
using FluentValidation.TestHelper;
using HealthPlatform.Application.Admin.Analytics;
using HealthPlatform.Application.Admin.Analytics.ExportAdminAnalyticsReport;
using HealthPlatform.Application.Analytics;
using Moq;
using Xunit;

namespace HealthPlatform.Tests.Unit.Admin;

public sealed class ExportAdminAnalyticsReportQueryHandlerTests
{
    [Fact]
    public async Task Handle_exports_revenue_csv_with_expected_headers_and_rows()
    {
        var analyticsClient = new Mock<IAnalyticsClient>();
        analyticsClient
            .Setup(c => c.GetRevenueAsync(
                new DateOnly(2026, 7, 1),
                new DateOnly(2026, 7, 31),
                null,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(
            [
                new RevenueRow(new DateOnly(2026, 7, 15), "USD", 2, 5000),
                new RevenueRow(new DateOnly(2026, 7, 16), "ZAR", 1, 1200)
            ]);

        var handler = new ExportAdminAnalyticsReportQueryHandler(analyticsClient.Object);

        var result = await handler.Handle(
            new ExportAdminAnalyticsReportQuery(
                AdminAnalyticsReportType.Revenue,
                new DateOnly(2026, 7, 1),
                new DateOnly(2026, 7, 31)),
            CancellationToken.None);

        Assert.Equal("text/csv", result.ContentType);
        Assert.Equal("admin-revenue-2026-07-01_2026-07-31.csv", result.FileName);

        var csv = Encoding.UTF8.GetString(result.Content).TrimStart('\uFEFF');
        Assert.Contains("period_date,currency,completed_transaction_count,total_amount_minor_units", csv);
        Assert.Contains("2026-07-15,USD,2,5000", csv);
        Assert.Contains("2026-07-16,ZAR,1,1200", csv);
    }

    [Fact]
    public async Task Handle_exports_consultation_volumes_csv()
    {
        var analyticsClient = new Mock<IAnalyticsClient>();
        analyticsClient
            .Setup(c => c.GetConsultationVolumesAsync(
                new DateOnly(2026, 7, 1),
                new DateOnly(2026, 7, 31),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(
            [
                new ConsultationVolumeRow(
                    new DateOnly(2026, 7, 10),
                    "completed",
                    "general",
                    "virtual",
                    3)
            ]);

        var handler = new ExportAdminAnalyticsReportQueryHandler(analyticsClient.Object);
        var result = await handler.Handle(
            new ExportAdminAnalyticsReportQuery(
                AdminAnalyticsReportType.ConsultationVolumes,
                new DateOnly(2026, 7, 1),
                new DateOnly(2026, 7, 31)),
            CancellationToken.None);

        var csv = Encoding.UTF8.GetString(result.Content).TrimStart('\uFEFF');
        Assert.Contains("period_date,status,consultation_type,appointment_type,appointment_count", csv);
        Assert.Contains("2026-07-10,completed,general,virtual,3", csv);
        Assert.Equal("admin-consultation-volumes-2026-07-01_2026-07-31.csv", result.FileName);
    }

    [Fact]
    public async Task Handle_exports_header_only_csv_when_analytics_are_zero_data()
    {
        var analyticsClient = new Mock<IAnalyticsClient>();
        analyticsClient
            .Setup(c => c.GetRevenueAsync(
                new DateOnly(2026, 7, 1),
                new DateOnly(2026, 7, 31),
                null,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var handler = new ExportAdminAnalyticsReportQueryHandler(analyticsClient.Object);
        var result = await handler.Handle(
            new ExportAdminAnalyticsReportQuery(
                AdminAnalyticsReportType.Revenue,
                new DateOnly(2026, 7, 1),
                new DateOnly(2026, 7, 31)),
            CancellationToken.None);

        var csv = Encoding.UTF8.GetString(result.Content).TrimStart('\uFEFF');
        Assert.Equal("period_date,currency,completed_transaction_count,total_amount_minor_units\r\n", csv);
    }
}

public sealed class ExportAdminAnalyticsReportQueryValidatorTests
{
    private readonly ExportAdminAnalyticsReportQueryValidator _validator = new();

    [Fact]
    public void Validate_accepts_valid_range()
    {
        var result = _validator.TestValidate(
            new ExportAdminAnalyticsReportQuery(
                AdminAnalyticsReportType.UserGrowth,
                new DateOnly(2026, 1, 1),
                new DateOnly(2026, 1, 31)));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_rejects_from_after_to()
    {
        var result = _validator.TestValidate(
            new ExportAdminAnalyticsReportQuery(
                AdminAnalyticsReportType.Revenue,
                new DateOnly(2026, 2, 1),
                new DateOnly(2026, 1, 1)));

        result.ShouldHaveValidationErrorFor(x => x);
    }

    [Fact]
    public void Validate_rejects_range_above_max_days()
    {
        var result = _validator.TestValidate(
            new ExportAdminAnalyticsReportQuery(
                AdminAnalyticsReportType.Revenue,
                new DateOnly(2025, 1, 1),
                new DateOnly(2026, 12, 31)));

        result.ShouldHaveValidationErrorFor(x => x);
    }
}

public sealed class AdminAnalyticsCsvSerializerTests
{
    [Fact]
    public void SerializeGeographicDistribution_escapes_commas_in_address()
    {
        var bytes = AdminAnalyticsCsvSerializer.SerializeGeographicDistribution(
        [
            new GeographicDistributionRow(
                "doctor",
                Guid.Parse("11111111-1111-1111-1111-111111111111"),
                "Dr. Moyo",
                "12 Samora Machel Ave, Harare",
                -17.8252,
                31.0335,
                4)
        ]);

        var csv = Encoding.UTF8.GetString(bytes).TrimStart('\uFEFF');
        Assert.Contains("\"12 Samora Machel Ave, Harare\"", csv);
        Assert.Contains("-17.825200,31.033500,4", csv);
    }
}
