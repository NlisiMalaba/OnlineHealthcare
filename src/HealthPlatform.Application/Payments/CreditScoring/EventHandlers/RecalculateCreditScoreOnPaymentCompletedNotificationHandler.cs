using HealthPlatform.Application.Appointments.Notifications;
using HealthPlatform.Application.Exceptions;
using MediatR;

namespace HealthPlatform.Application.Payments.CreditScoring.EventHandlers;

public sealed class RecalculateCreditScoreOnPaymentCompletedNotificationHandler(
    IPaymentRepository paymentRepository,
    IMediator mediator)
    : INotificationHandler<PaymentCompletedNotification>
{
    public async Task Handle(PaymentCompletedNotification notification, CancellationToken ct)
    {
        var payment = await paymentRepository.GetByIdAsync(notification.PaymentId, ct)
            ?? throw new NotFoundException("PAYMENT_NOT_FOUND", "Payment was not found.");

        await mediator.Send(new RecalculatePatientCreditScoreCommand(payment.PatientId), ct);
    }
}
