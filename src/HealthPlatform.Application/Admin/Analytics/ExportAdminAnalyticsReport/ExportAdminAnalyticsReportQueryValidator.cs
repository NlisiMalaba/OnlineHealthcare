using FluentValidation;

namespace HealthPlatform.Application.Admin.Analytics.ExportAdminAnalyticsReport;

public sealed class ExportAdminAnalyticsReportQueryValidator
    : AbstractValidator<ExportAdminAnalyticsReportQuery>
{
    public ExportAdminAnalyticsReportQueryValidator()
    {
        RuleFor(x => x.ReportType).IsInEnum();
        RuleFor(x => x.From)
            .Must(date => date.Year is >= 2000 and <= 9999)
            .WithMessage("From date year must be between 2000 and 9999.");
        RuleFor(x => x.To)
            .Must(date => date.Year is >= 2000 and <= 9999)
            .WithMessage("To date year must be between 2000 and 9999.");
        RuleFor(x => x)
            .Must(query => query.From <= query.To)
            .WithMessage("From date must be on or before To date.");
        RuleFor(x => x)
            .Must(query => query.To.DayNumber - query.From.DayNumber + 1 <= AdminAnalyticsPolicies.MaxRangeDays)
            .WithMessage($"Date range cannot exceed {AdminAnalyticsPolicies.MaxRangeDays} days.");
    }
}
