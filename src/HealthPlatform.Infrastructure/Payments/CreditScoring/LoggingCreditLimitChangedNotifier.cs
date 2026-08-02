using HealthPlatform.Application.Payments.CreditScoring;
using Microsoft.Extensions.Logging;

namespace HealthPlatform.Infrastructure.Payments.CreditScoring;

public sealed class LoggingCreditLimitChangedNotifier(
    ILogger<LoggingCreditLimitChangedNotifier> logger) : ICreditLimitChangedNotifier
{
    public Task NotifyLimitChangedAsync(
        Guid patientUserId,
        Guid patientId,
        long previousCreditLimitMinorUnits,
        long newCreditLimitMinorUnits,
        decimal creditScore,
        string currency,
        CancellationToken ct)
    {
        logger.LogInformation(
            "Credit limit changed for patient {PatientId}: {PreviousLimit} -> {NewLimit} {Currency} (score {Score}).",
            patientId,
            previousCreditLimitMinorUnits,
            newCreditLimitMinorUnits,
            currency,
            creditScore);

        return Task.CompletedTask;
    }
}
