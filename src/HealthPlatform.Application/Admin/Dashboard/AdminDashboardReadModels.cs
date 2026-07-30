namespace HealthPlatform.Application.Admin.Dashboard;

public sealed record AdminTransactionVolumeReadModel(
    string Currency,
    long TotalAmountMinorUnits,
    long CompletedTransactionCount);

public sealed record AdminDashboardMetricsReadModel(
    int TotalPatients,
    int TotalDoctors,
    int TotalPharmacies,
    int TotalLabPartners,
    int DailyActiveUsers,
    IReadOnlyList<AdminTransactionVolumeReadModel> TransactionVolumes);
