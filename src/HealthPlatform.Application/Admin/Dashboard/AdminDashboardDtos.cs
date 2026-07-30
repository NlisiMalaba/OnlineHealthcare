namespace HealthPlatform.Application.Admin.Dashboard;

public sealed record AdminTransactionVolumeDto(
    string Currency,
    long TotalAmountMinorUnits,
    long CompletedTransactionCount);

public sealed record AdminDashboardMetricsDto(
    DateOnly MetricsDate,
    int TotalPatients,
    int TotalDoctors,
    int TotalPharmacies,
    int TotalLabPartners,
    int DailyActiveUsers,
    long CompletedTransactionCount,
    IReadOnlyList<AdminTransactionVolumeDto> TransactionVolumes);
