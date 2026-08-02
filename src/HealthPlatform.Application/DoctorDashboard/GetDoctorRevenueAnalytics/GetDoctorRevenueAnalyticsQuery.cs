using HealthPlatform.Application.Behaviors;

namespace HealthPlatform.Application.DoctorDashboard.GetDoctorRevenueAnalytics;

public sealed record GetDoctorRevenueAnalyticsQuery(
    DateOnly? From = null,
    DateOnly? To = null) : IQuery<DoctorRevenueAnalyticsDto>;
