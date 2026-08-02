using HealthPlatform.Domain.Events;

namespace HealthPlatform.Domain.Payments.CreditLine.Events;

public sealed record CreditLimitChangedDomainEvent(
    Guid CreditLineId,
    Guid PatientId,
    long PreviousCreditLimitMinorUnits,
    long NewCreditLimitMinorUnits,
    decimal CreditScore,
    string Currency,
    DateTime ChangedAtUtc) : DomainEvent;
