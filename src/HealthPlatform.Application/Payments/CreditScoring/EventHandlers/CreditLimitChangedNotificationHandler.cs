using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Identity;
using HealthPlatform.Application.Payments.CreditLine.Notifications;
using MediatR;

namespace HealthPlatform.Application.Payments.CreditScoring.EventHandlers;

public sealed class CreditLimitChangedNotificationHandler(
    IPatientRepository patientRepository,
    ICreditLimitChangedNotifier creditLimitChangedNotifier)
    : INotificationHandler<CreditLimitChangedNotification>
{
    public async Task Handle(CreditLimitChangedNotification notification, CancellationToken ct)
    {
        var patient = await patientRepository.GetByIdAsync(notification.PatientId, ct)
            ?? throw new NotFoundException("PATIENT_NOT_FOUND", "Patient profile was not found.");

        await creditLimitChangedNotifier.NotifyLimitChangedAsync(
            patient.UserId,
            notification.PatientId,
            notification.PreviousCreditLimitMinorUnits,
            notification.NewCreditLimitMinorUnits,
            notification.CreditScore,
            notification.Currency,
            ct);
    }
}
