using FluentValidation;

namespace HealthPlatform.Application.DoctorDashboard.GetDoctorRevenueAnalytics;

public sealed class GetDoctorRevenueAnalyticsQueryValidator : AbstractValidator<GetDoctorRevenueAnalyticsQuery>
{
    public GetDoctorRevenueAnalyticsQueryValidator()
    {
        RuleFor(x => x.From)
            .Must(date => date is null || date.Value.Year is >= 2000 and <= 9999)
            .WithMessage("From date year must be between 2000 and 9999.");

        RuleFor(x => x.To)
            .Must(date => date is null || date.Value.Year is >= 2000 and <= 9999)
            .WithMessage("To date year must be between 2000 and 9999.");

        RuleFor(x => x)
            .Must(query => !query.From.HasValue || !query.To.HasValue || query.From.Value <= query.To.Value)
            .WithMessage("From date must be on or before To date.");

        RuleFor(x => x)
            .Must(query =>
            {
                if (!query.From.HasValue || !query.To.HasValue)
                {
                    return true;
                }

                return query.To.Value.DayNumber - query.From.Value.DayNumber + 1
                    <= DoctorDashboardPolicies.MaxRevenueRangeDays;
            })
            .WithMessage($"Date range cannot exceed {DoctorDashboardPolicies.MaxRevenueRangeDays} days.");
    }
}
