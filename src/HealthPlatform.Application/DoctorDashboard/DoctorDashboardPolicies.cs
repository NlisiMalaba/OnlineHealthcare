namespace HealthPlatform.Application.DoctorDashboard;

public static class DoctorDashboardPolicies
{
    public const int MaxStalenessMinutes = 5;

    public static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(MaxStalenessMinutes);

    public const int UpcomingAppointmentsLimit = 20;

    public const int RecentConsultationsLimit = 10;

    public const int PendingPrescriptionsLimit = 50;

    public const int PatientListLimit = 100;

    public const int DefaultRevenueRangeDays = 30;

    public const int MaxRevenueRangeDays = 366;
}
