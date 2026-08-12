using HealthPlatform.Application.Appointments;
using HealthPlatform.Application.Outbox;
using HealthPlatform.Application.Payments;
using HealthPlatform.Application.PharmacyOrders;
using HealthPlatform.Domain.Appointments;
using HealthPlatform.Domain.Appointments.Events;
using HealthPlatform.Domain.Payments;
using HealthPlatform.Tests.Support;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace HealthPlatform.Tests.Unit.Payments;

public sealed class PaymentFailureCompensationServiceTests
{
    [Fact]
    public async Task CompensateAsync_releases_slot_and_expires_pending_appointment_after_retention()
    {
        var failedAtUtc = DateTime.UtcNow;
        var retentionExpiresAtUtc = failedAtUtc.Add(PaymentPolicies.PendingRetentionWindow);
        var nowUtc = retentionExpiresAtUtc.AddMinutes(1);

        var appointment = Appointment.CreatePendingPayment(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            ConsultationType.General,
            failedAtUtc.AddDays(1),
            failedAtUtc.AddMinutes(2));
        appointment.RetainPendingAfterPaymentFailure(failedAtUtc, PaymentPolicies.PendingRetentionWindow);

        var payment = Payment.RecordFailure(
            appointment.PatientId,
            2500,
            "USD",
            PaymentMethod.Card,
            PaymentGatewayType.Stripe,
            "ref_failed",
            appointment.Id,
            null,
            null,
            "card_declined",
            "Declined.",
            failedAtUtc,
            retentionExpiresAtUtc);

        var paymentRepository = new Mock<IPaymentRepository>();
        paymentRepository
            .Setup(r => r.GetByIdAsync(payment.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(payment);
        paymentRepository
            .Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var appointmentRepository = new Mock<IAppointmentRepository>();
        appointmentRepository
            .Setup(r => r.GetByIdAsync(appointment.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(appointment);
        appointmentRepository
            .Setup(r => r.UpdateAsync(appointment, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var slotHoldService = new Mock<ISlotHoldService>();
        slotHoldService
            .Setup(s => s.ReleaseHoldAsync(appointment.SlotId, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var outboxRepository = new Mock<IOutboxRepository>();
        outboxRepository
            .Setup(r => r.EnqueueAsync(It.IsAny<AppointmentPaymentRetentionExpiredDomainEvent>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var domainEventPublisher = new Mock<IDomainEventPublisher>();
        domainEventPublisher
            .Setup(p => p.PublishAsync(It.IsAny<AppointmentPaymentRetentionExpiredDomainEvent>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var service = CreateService(
            paymentRepository.Object,
            appointmentRepository.Object,
            slotHoldService.Object,
            outboxRepository.Object,
            domainEventPublisher.Object,
            new FakeTimeProvider(nowUtc));

        var result = await service.CompensateAsync(payment.Id, CancellationToken.None);

        Assert.True(result.AppointmentCompensated);
        Assert.True(result.SlotReleased);
        Assert.Equal(AppointmentStatus.Cancelled, appointment.Status);
        Assert.Equal("payment_failure_retention_expired", appointment.CancellationReason);

        slotHoldService.Verify(
            s => s.ReleaseHoldAsync(appointment.SlotId, It.IsAny<CancellationToken>()),
            Times.Once);
        outboxRepository.Verify(
            r => r.EnqueueAsync(
                It.IsAny<AppointmentPaymentRetentionExpiredDomainEvent>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CompensateAsync_defers_while_retention_window_open()
    {
        var failedAtUtc = DateTime.UtcNow;
        var retentionExpiresAtUtc = failedAtUtc.Add(PaymentPolicies.PendingRetentionWindow);
        var nowUtc = failedAtUtc.AddMinutes(1);

        var appointment = Appointment.CreatePendingPayment(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            ConsultationType.General,
            failedAtUtc.AddDays(1),
            failedAtUtc.AddMinutes(2));

        var payment = Payment.RecordFailure(
            appointment.PatientId,
            2500,
            "USD",
            PaymentMethod.Card,
            PaymentGatewayType.Stripe,
            "ref_failed",
            appointment.Id,
            null,
            null,
            "card_declined",
            "Declined.",
            failedAtUtc,
            retentionExpiresAtUtc);

        var paymentRepository = new Mock<IPaymentRepository>();
        paymentRepository
            .Setup(r => r.GetByIdAsync(payment.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(payment);

        var slotHoldService = new Mock<ISlotHoldService>();
        var service = CreateService(
            paymentRepository.Object,
            new Mock<IAppointmentRepository>().Object,
            slotHoldService.Object,
            new Mock<IOutboxRepository>().Object,
            new Mock<IDomainEventPublisher>().Object,
            new FakeTimeProvider(nowUtc));

        var result = await service.CompensateAsync(payment.Id, CancellationToken.None);

        Assert.False(result.AppointmentCompensated);
        Assert.False(result.SlotReleased);
        slotHoldService.Verify(
            s => s.ReleaseHoldAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task CompensateAsync_is_idempotent_when_appointment_no_longer_pending_payment()
    {
        var failedAtUtc = DateTime.UtcNow;
        var retentionExpiresAtUtc = failedAtUtc.Add(PaymentPolicies.PendingRetentionWindow);
        var nowUtc = retentionExpiresAtUtc.AddMinutes(1);

        var appointment = Appointment.CreatePendingPayment(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            ConsultationType.General,
            failedAtUtc.AddDays(1),
            failedAtUtc.AddMinutes(2));
        appointment.ConfirmOnPayment(failedAtUtc.AddMinutes(1));

        var payment = Payment.RecordFailure(
            appointment.PatientId,
            2500,
            "USD",
            PaymentMethod.Card,
            PaymentGatewayType.Stripe,
            "ref_failed",
            appointment.Id,
            null,
            null,
            "card_declined",
            "Declined.",
            failedAtUtc,
            retentionExpiresAtUtc);

        var paymentRepository = new Mock<IPaymentRepository>();
        paymentRepository
            .Setup(r => r.GetByIdAsync(payment.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(payment);
        paymentRepository
            .Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var appointmentRepository = new Mock<IAppointmentRepository>();
        appointmentRepository
            .Setup(r => r.GetByIdAsync(appointment.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(appointment);

        var slotHoldService = new Mock<ISlotHoldService>();
        var service = CreateService(
            paymentRepository.Object,
            appointmentRepository.Object,
            slotHoldService.Object,
            new Mock<IOutboxRepository>().Object,
            new Mock<IDomainEventPublisher>().Object,
            new FakeTimeProvider(nowUtc));

        var result = await service.CompensateAsync(payment.Id, CancellationToken.None);

        Assert.False(result.AppointmentCompensated);
        Assert.False(result.SlotReleased);
        Assert.Equal(AppointmentStatus.Confirmed, appointment.Status);
        slotHoldService.Verify(
            s => s.ReleaseHoldAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    private static PaymentFailureCompensationService CreateService(
        IPaymentRepository paymentRepository,
        IAppointmentRepository appointmentRepository,
        ISlotHoldService slotHoldService,
        IOutboxRepository outboxRepository,
        IDomainEventPublisher domainEventPublisher,
        TimeProvider timeProvider) =>
        new(
            paymentRepository,
            appointmentRepository,
            new Mock<IMedicationOrderRepository>().Object,
            slotHoldService,
            outboxRepository,
            domainEventPublisher,
            timeProvider,
            NullLogger<PaymentFailureCompensationService>.Instance);
}
