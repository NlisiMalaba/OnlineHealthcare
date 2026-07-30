using FluentValidation;

namespace HealthPlatform.Application.Admin.Dashboard.GetAdminDashboardMetrics;

public sealed class GetAdminDashboardMetricsQueryValidator : AbstractValidator<GetAdminDashboardMetricsQuery>
{
    public GetAdminDashboardMetricsQueryValidator()
    {
        RuleFor(x => x.MetricsDate)
            .Must(date => date is null || date.Value.Year is >= 2000 and <= 9999)
            .WithMessage("Metrics date year must be between 2000 and 9999.");
    }
}
