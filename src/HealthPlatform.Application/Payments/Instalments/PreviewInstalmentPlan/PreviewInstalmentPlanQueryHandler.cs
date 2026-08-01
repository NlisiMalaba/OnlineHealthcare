using HealthPlatform.Application.Admin.Configuration;
using HealthPlatform.Application.Exceptions;
using HealthPlatform.Domain.Payments.Instalments;
using MediatR;

namespace HealthPlatform.Application.Payments.Instalments.PreviewInstalmentPlan;

public sealed class PreviewInstalmentPlanQueryHandler(
    IPlatformConfigurationProvider platformConfigurationProvider)
    : IRequestHandler<PreviewInstalmentPlanQuery, InstalmentPlanPreviewDto>
{
    public async Task<InstalmentPlanPreviewDto> Handle(PreviewInstalmentPlanQuery request, CancellationToken ct)
    {
        var settings = await platformConfigurationProvider.GetAsync(ct);

        if (request.InstalmentCount > settings.InstalmentMaxInstalments)
        {
            throw new DomainException(
                InstalmentErrorCodes.InvalidInstalmentPlan,
                $"Instalment count cannot exceed {settings.InstalmentMaxInstalments}.");
        }

        if (!InstalmentPolicies.MeetsMinimumExpense(
                request.TotalAmountMinorUnits,
                settings.InstalmentMinimumExpenseMinorUnits))
        {
            throw new DomainException(
                InstalmentErrorCodes.ExpenseBelowThreshold,
                $"Healthcare expense must be at least {settings.InstalmentMinimumExpenseMinorUnits} minor units to qualify for an instalment plan.");
        }

        var schedule = InstalmentPolicies.BuildSchedule(
            request.TotalAmountMinorUnits,
            request.InstalmentCount,
            request.Frequency,
            request.FirstDueDate);

        return InstalmentMappings.ToPreviewDto(
            request.TotalAmountMinorUnits,
            request.Frequency,
            request.InstalmentCount,
            request.Currency,
            request.FirstDueDate,
            schedule);
    }
}
