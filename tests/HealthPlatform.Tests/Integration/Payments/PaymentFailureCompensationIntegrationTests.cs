using HealthPlatform.Application.Appointments;
using HealthPlatform.Application.Appointments.BookAppointment;
using HealthPlatform.Application.Identity.RegisterPatient;
using HealthPlatform.Application.Payments;
using HealthPlatform.Domain.Appointments;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.Payments;
using HealthPlatform.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Integration.Payments;

/// <summary>
/// End-to-end: book appointment → payment failure (P17 retain pending) → compensating
/// transaction after retention expires releases the slot and cancels the booking.
/// </summary>
public sealed class PaymentFailureCompensationIntegrationTests : IAsyncLifetime
{
    private FakeTimeProvider _clock = null!;
    private PatientRegistrationTestHost _host = null!;

    public async Task InitializeAsync()
    {
        _clock = new FakeTimeProvider(DateTime.UtcNow);
        _host = new PatientRegistrationTestHost(timeProvider: _clock);
        await Task.CompletedTask;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task Booking_payment_failure_then_compensation_cancels_appointment_and_releases_slot()
    {
        var doctorRegistration = await _host.Sender.Send(
            DoctorRegistrationTestData.CreateValidCommand(),
            CancellationToken.None);

        var doctor = await _host.DbContext.Doctors
            .Include(d => d.AvailabilitySlots)
            .SingleAsync(d => d.Id == doctorRegistration.DoctorId);

        var slotId = doctor.AvailabilitySlots.First().Id;

        await _host.Sender.Send(
            new RegisterPatientCommand(
                PatientAuthProvider.Email,
                "Compensation Flow Patient",
                null,
                $"compensation-flow-{Guid.NewGuid():N}@example.com",
                PatientRegistrationTestHost.ValidPassword,
                null),
            CancellationToken.None);

        var patient = await _host.DbContext.Patients.SingleAsync();
        _host.CurrentUser.UserId = patient.UserId;

        var booking = await _host.Sender.Send(
            new BookAppointmentCommand(
                doctor.Id,
                slotId,
                DateTime.UtcNow.AddHours(6)),
            CancellationToken.None);

        var slotHoldService = _host.GetRequiredService<ISlotHoldService>();
        Assert.True(await slotHoldService.IsSlotHeldAsync(slotId, CancellationToken.None));

        _host.PaymentFailedNotifier.Notifications.Clear();
        var scheduler = _host.GetRequiredService<CapturingPaymentFailureCompensationScheduler>();
        scheduler.Scheduled.Clear();

        var failedAtUtc = _clock.UtcNow;
        var failureService = _host.GetRequiredService<IPaymentFailureService>();
        var failure = await failureService.RecordFailureAsync(
            new RecordPaymentFailureRequest(
                patient.Id,
                4500,
                "USD",
                PaymentMethod.Card,
                PaymentGatewayType.Stripe,
                $"ref_comp_{Guid.NewGuid():N}",
                booking.AppointmentId,
                null,
                null,
                "card_declined",
                "Card was declined.",
                failedAtUtc),
            CancellationToken.None);

        var appointmentAfterFailure = await _host.DbContext.Appointments
            .AsNoTracking()
            .SingleAsync(a => a.Id == booking.AppointmentId);
        Assert.Equal(AppointmentStatus.PendingPayment, appointmentAfterFailure.Status);
        Assert.True(await slotHoldService.IsSlotHeldAsync(slotId, CancellationToken.None));

        var scheduled = Assert.Single(scheduler.Scheduled);
        Assert.Equal(failure.PaymentId, scheduled.PaymentId);
        Assert.Equal(failure.RetentionExpiresAtUtc, scheduled.RunAtUtc);

        var notification = Assert.Single(_host.PaymentFailedNotifier.Notifications);
        Assert.Equal(failure.PaymentId, notification.PaymentId);
        Assert.Equal(booking.AppointmentId, notification.AppointmentId);

        // Advancing past retention expires the Redis/in-memory TTL, but the appointment
        // must remain pending until the outbox-driven compensating transaction runs.
        _clock.SetUtcNow(failure.RetentionExpiresAtUtc.AddMinutes(1));

        var appointmentBeforeCompensation = await _host.DbContext.Appointments
            .AsNoTracking()
            .SingleAsync(a => a.Id == booking.AppointmentId);
        Assert.Equal(AppointmentStatus.PendingPayment, appointmentBeforeCompensation.Status);

        var compensationService = _host.GetRequiredService<IPaymentFailureCompensationService>();
        var compensation = await compensationService.CompensateAsync(
            failure.PaymentId,
            CancellationToken.None);

        Assert.True(compensation.AppointmentCompensated);
        Assert.True(compensation.SlotReleased);

        var appointmentAfterCompensation = await _host.DbContext.Appointments
            .AsNoTracking()
            .SingleAsync(a => a.Id == booking.AppointmentId);
        Assert.Equal(AppointmentStatus.Cancelled, appointmentAfterCompensation.Status);
        Assert.Equal(
            "payment_failure_retention_expired",
            appointmentAfterCompensation.CancellationReason);
        Assert.False(await slotHoldService.IsSlotHeldAsync(slotId, CancellationToken.None));
    }

    [Fact]
    public async Task Compensation_is_deferred_while_retention_window_is_open()
    {
        var doctorRegistration = await _host.Sender.Send(
            DoctorRegistrationTestData.CreateValidCommand(),
            CancellationToken.None);

        var doctor = await _host.DbContext.Doctors
            .Include(d => d.AvailabilitySlots)
            .SingleAsync(d => d.Id == doctorRegistration.DoctorId);

        var slotId = doctor.AvailabilitySlots.First().Id;

        await _host.Sender.Send(
            new RegisterPatientCommand(
                PatientAuthProvider.Email,
                "Deferred Compensation Patient",
                null,
                $"deferred-comp-{Guid.NewGuid():N}@example.com",
                PatientRegistrationTestHost.ValidPassword,
                null),
            CancellationToken.None);

        var patient = await _host.DbContext.Patients.SingleAsync();
        _host.CurrentUser.UserId = patient.UserId;

        var booking = await _host.Sender.Send(
            new BookAppointmentCommand(
                doctor.Id,
                slotId,
                DateTime.UtcNow.AddHours(6)),
            CancellationToken.None);

        var failedAtUtc = _clock.UtcNow;
        var failure = await _host.GetRequiredService<IPaymentFailureService>().RecordFailureAsync(
            new RecordPaymentFailureRequest(
                patient.Id,
                3200,
                "USD",
                PaymentMethod.MobileMoney,
                PaymentGatewayType.Flutterwave,
                $"ref_defer_{Guid.NewGuid():N}",
                booking.AppointmentId,
                null,
                null,
                "gateway_timeout",
                "Gateway timed out.",
                failedAtUtc),
            CancellationToken.None);

        _clock.SetUtcNow(failedAtUtc.AddMinutes(1));

        var compensation = await _host.GetRequiredService<IPaymentFailureCompensationService>()
            .CompensateAsync(failure.PaymentId, CancellationToken.None);

        Assert.False(compensation.AppointmentCompensated);
        Assert.False(compensation.SlotReleased);

        var appointment = await _host.DbContext.Appointments
            .AsNoTracking()
            .SingleAsync(a => a.Id == booking.AppointmentId);
        Assert.Equal(AppointmentStatus.PendingPayment, appointment.Status);
        Assert.True(
            await _host.GetRequiredService<ISlotHoldService>()
                .IsSlotHeldAsync(slotId, CancellationToken.None));
    }
}
