using HealthPlatform.Application.Behaviors;

namespace HealthPlatform.Application.DoctorDashboard.GetDoctorPatientAnalytics;

public sealed record GetDoctorPatientAnalyticsQuery(
    DateOnly? From = null,
    DateOnly? To = null) : IQuery<DoctorPatientAnalyticsDto>;
