namespace HealthPlatform.Application.Payments.CreditScoring;

public interface ICreditLimitChangedNotifier
{
    Task NotifyLimitChangedAsync(
        Guid patientUserId,
        Guid patientId,
        long previousCreditLimitMinorUnits,
        long newCreditLimitMinorUnits,
        decimal creditScore,
        string currency,
        CancellationToken ct);
}
