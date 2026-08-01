namespace HealthPlatform.Application.Admin.Analytics;

public sealed record AdminAnalyticsCsvExportDto(
    byte[] Content,
    string FileName,
    string ContentType = AdminAnalyticsPolicies.CsvContentType);

public sealed record ConsultationVolumeRow(
    DateOnly PeriodDate,
    string Status,
    string ConsultationType,
    string AppointmentType,
    int AppointmentCount);

public sealed record RevenueRow(
    DateOnly PeriodDate,
    string Currency,
    int CompletedTransactionCount,
    long TotalAmountMinorUnits);

public sealed record UserGrowthRow(
    DateOnly PeriodDate,
    string EntityType,
    int RegistrationsCount);

public sealed record GeographicDistributionRow(
    string EntityType,
    Guid EntityId,
    string Name,
    string Address,
    double? Latitude,
    double? Longitude,
    int CompletedConsultationsInRange);
