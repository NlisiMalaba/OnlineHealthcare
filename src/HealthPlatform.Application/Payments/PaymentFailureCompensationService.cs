using HealthPlatform.Application.Appointments;
using HealthPlatform.Application.Outbox;
using HealthPlatform.Domain.Appointments;
using HealthPlatform.Domain.Events;
using Microsoft.Extensions.Logging;

namespace HealthPlatform.Application.Payments;

public sealed class PaymentFailureCompensationService(
    IPaymentRepository paymentRepository,
    IAppointmentRepository appointmentRepository,
    ISlotHoldService slotHoldService,
    IOutboxRepository outboxRepository,
    IDomainEventPublisher domainEventPublisher,
    TimeProvider timeProvider,
    ILogger<PaymentFailureCompensationService> logger)
    : IPaymentFailureCompensationService
{
    public async Task<PaymentFailureCompensationResultDto> CompensateAsync(
        Guid paymentId,
        CancellationToken ct)
    {
        var payment = await paymentRepository.GetByIdAsync(paymentId, ct);
        if (payment is null)
        {
            logger.LogWarning(
                "Payment failure compensation skipped; payment {PaymentId} was not found.",
                paymentId);
            return new PaymentFailureCompensationResultDto(paymentId, false, false, false);
        }

        var nowUtc = timeProvider.GetUtcNow().UtcDateTime;
        if (payment.RetentionExpiresAtUtc is { } retentionExpires && nowUtc < retentionExpires)
        {
            logger.LogDebug(
                "Payment failure compensation deferred; retention for {PaymentId} expires at {RetentionExpiresAtUtc}.",
                paymentId,
                retentionExpires);
            return new PaymentFailureCompensationResultDto(paymentId, false, false, false);
        }

        var appointmentCompensated = false;
        var slotReleased = false;

        if (payment.AppointmentId is { } appointmentId)
        {
            (appointmentCompensated, slotReleased) =
                await CompensateAppointmentAsync(appointmentId, payment.Id, nowUtc, ct);
        }

        await paymentRepository.SaveChangesAsync(ct);

        logger.LogInformation(
            "Payment failure compensation for {PaymentId}: appointment={AppointmentCompensated}, slotReleased={SlotReleased}.",
            paymentId,
            appointmentCompensated,
            slotReleased);

        return new PaymentFailureCompensationResultDto(
            paymentId,
            appointmentCompensated,
            false,
            slotReleased);
    }

    private async Task<(bool Compensated, bool SlotReleased)> CompensateAppointmentAsync(
        Guid appointmentId,
        Guid paymentId,
        DateTime nowUtc,
        CancellationToken ct)
    {
        var appointment = await appointmentRepository.GetByIdAsync(appointmentId, ct);
        if (appointment is null || appointment.Status != AppointmentStatus.PendingPayment)
        {
            return (false, false);
        }

        if (!appointment.TryExpireAfterFailedPaymentRetention(nowUtc, paymentId))
        {
            return (false, false);
        }

        await appointmentRepository.UpdateAsync(appointment, ct);
        await slotHoldService.ReleaseHoldAsync(appointment.SlotId, ct);
        await PublishDomainEventsAsync(appointment.DomainEvents, ct);
        appointment.ClearDomainEvents();

        return (true, true);
    }

    private async Task PublishDomainEventsAsync(
        IReadOnlyCollection<IDomainEvent> domainEvents,
        CancellationToken ct)
    {
        foreach (var domainEvent in domainEvents.ToList())
        {
            await outboxRepository.EnqueueAsync(domainEvent, ct);
            await domainEventPublisher.PublishAsync(domainEvent, ct);
        }
    }
}
