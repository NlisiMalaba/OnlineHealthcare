using HealthPlatform.Application.Payments.Notifications;
using MediatR;
using Microsoft.Extensions.Logging;

namespace HealthPlatform.Application.Payments.EventHandlers;

/// <summary>
/// Outbox-driven scheduling of compensating transactions after payment failure
/// (slot release + expire pending booking/order when retention elapses).
/// </summary>
public sealed class PaymentFailedCompensationHandler(
    IPaymentFailureCompensationScheduler compensationScheduler,
    ILogger<PaymentFailedCompensationHandler> logger)
    : INotificationHandler<PaymentFailedNotification>
{
    public Task Handle(PaymentFailedNotification notification, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        compensationScheduler.ScheduleCompensation(
            notification.PaymentId,
            notification.RetentionExpiresAtUtc);

        logger.LogInformation(
            "Scheduled payment-failure compensation for payment {PaymentId} at {RunAtUtc}.",
            notification.PaymentId,
            notification.RetentionExpiresAtUtc);

        return Task.CompletedTask;
    }
}
