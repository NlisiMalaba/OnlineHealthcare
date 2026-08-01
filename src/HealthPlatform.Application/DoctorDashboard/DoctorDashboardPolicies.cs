namespace HealthPlatform.Application.DoctorDashboard;

public static class DoctorDashboardPolicies
{
    public const int MaxStalenessMinutes = 5;

    public static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(MaxStalenessMinutes);

    public const int UpcomingAppointmentsLimit = 20;

    public const int RecentConsultationsLimit = 10;

    public const int PendingPrescriptionsLimit = 50;

    public const int PatientListLimit = 100;

    public const int DefaultAnalyticsRangeDays = 30;

    public const int MaxAnalyticsRangeDays = 366;

    public const int DefaultRevenueRangeDays = DefaultAnalyticsRangeDays;

    public const int MaxRevenueRangeDays = MaxAnalyticsRangeDays;

    public const string CsvContentType = "text/csv";

    public static (DateOnly From, DateOnly To) ResolveAnalyticsRange(
        DateOnly? from,
        DateOnly? to,
        DateTime utcNow)
    {
        var today = DateOnly.FromDateTime(utcNow);
        var resolvedTo = to ?? today;
        var resolvedFrom = from ?? resolvedTo.AddDays(-(DefaultAnalyticsRangeDays - 1));
        return (resolvedFrom, resolvedTo);
    }
}
