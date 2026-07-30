namespace HealthPlatform.Application.Admin.Dashboard;

internal static class AdminDashboardMappings
{
    public static AdminDashboardMetricsDto ToMetricsDto(
        this AdminDashboardMetricsReadModel metrics,
        DateOnly metricsDate) =>
        new(
            metricsDate,
            metrics.TotalPatients,
            metrics.TotalDoctors,
            metrics.TotalPharmacies,
            metrics.TotalLabPartners,
            metrics.DailyActiveUsers,
            metrics.TransactionVolumes.Sum(volume => volume.CompletedTransactionCount),
            metrics.TransactionVolumes
                .Select(volume => new AdminTransactionVolumeDto(
                    volume.Currency,
                    volume.TotalAmountMinorUnits,
                    volume.CompletedTransactionCount))
                .ToList());
}
