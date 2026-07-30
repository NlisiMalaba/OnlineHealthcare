using HealthPlatform.Application.Admin.Dashboard;
using HealthPlatform.Application.Admin.Dashboard.GetAdminDashboardMetrics;
using HealthPlatform.Tests.Support;
using Moq;
using Xunit;

namespace HealthPlatform.Tests.Unit.Admin;

public sealed class GetAdminDashboardMetricsQueryHandlerTests
{
    [Fact]
    public async Task Handle_uses_provided_metrics_date_and_maps_repository_result()
    {
        var metricsDate = new DateOnly(2026, 7, 30);
        var repository = new Mock<IAdminDashboardRepository>();
        repository
            .Setup(r => r.GetMetricsAsync(metricsDate, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AdminDashboardMetricsReadModel(
                TotalPatients: 10,
                TotalDoctors: 4,
                TotalPharmacies: 2,
                TotalLabPartners: 1,
                DailyActiveUsers: 3,
                TransactionVolumes:
                [
                    new AdminTransactionVolumeReadModel("USD", 5000, 2),
                    new AdminTransactionVolumeReadModel("ZAR", 1200, 1)
                ]));

        var timeProvider = new FakeTimeProvider(new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        var handler = new GetAdminDashboardMetricsQueryHandler(repository.Object, timeProvider);

        var result = await handler.Handle(
            new GetAdminDashboardMetricsQuery(metricsDate),
            CancellationToken.None);

        Assert.Equal(metricsDate, result.MetricsDate);
        Assert.Equal(10, result.TotalPatients);
        Assert.Equal(4, result.TotalDoctors);
        Assert.Equal(2, result.TotalPharmacies);
        Assert.Equal(1, result.TotalLabPartners);
        Assert.Equal(3, result.DailyActiveUsers);
        Assert.Equal(3, result.CompletedTransactionCount);
        Assert.Equal(2, result.TransactionVolumes.Count);
        Assert.Equal("USD", result.TransactionVolumes[0].Currency);
        Assert.Equal(5000, result.TransactionVolumes[0].TotalAmountMinorUnits);
        repository.Verify(r => r.GetMetricsAsync(metricsDate, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_defaults_metrics_date_to_today_utc_from_time_provider()
    {
        var today = new DateOnly(2026, 7, 15);
        var repository = new Mock<IAdminDashboardRepository>();
        repository
            .Setup(r => r.GetMetricsAsync(today, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AdminDashboardMetricsReadModel(0, 0, 0, 0, 0, []));

        var timeProvider = new FakeTimeProvider(new DateTime(2026, 7, 15, 18, 30, 0, DateTimeKind.Utc));
        var handler = new GetAdminDashboardMetricsQueryHandler(repository.Object, timeProvider);

        var result = await handler.Handle(new GetAdminDashboardMetricsQuery(), CancellationToken.None);

        Assert.Equal(today, result.MetricsDate);
        repository.Verify(r => r.GetMetricsAsync(today, It.IsAny<CancellationToken>()), Times.Once);
    }
}
