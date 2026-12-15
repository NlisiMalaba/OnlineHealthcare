using FsCheck.Xunit;
using HealthPlatform.Application.Appointments.BookAppointment;
using HealthPlatform.Application.Identity.RegisterPatient;
using HealthPlatform.Application.Payments;
using HealthPlatform.Domain.Appointments;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.Payments;
using HealthPlatform.Tests.Arbitraries;
using HealthPlatform.Tests.Support;
using Microsoft.EntityFrameworkCore;

namespace HealthPlatform.Tests.Properties;

public sealed class FailedPaymentPreservesPendingStatePropertyTests
{
    // Feature: online-healthcare-platform, Property 17: Failed Payment Preserves Pending State
    [Property(Arbitrary = [typeof(PaymentFailureArbitraries)], MaxTest = 100)]
    public bool Failed_payment_keeps_target_pending_and_emits_failure_notification(
        PaymentFailureCase testCase) =>
        RunFailedPaymentInvariantAsync(testCase).GetAwaiter().GetResult();

    private static async Task<bool> RunFailedPaymentInvariantAsync(PaymentFailureCase testCase)
    {
        await using var host = new PatientRegistrationTestHost();

        await host.Sender.Send(
            new RegisterPatientCommand(
                PatientAuthProvider.Email,
                "Failure Property Patient",
                null,
                $"failure-property-{Guid.NewGuid():N}@example.com",
                PatientRegistrationTestHost.ValidPassword,
                null),
            CancellationToken.None);

        var patient = await host.DbContext.Patients.SingleAsync();
        host.CurrentUser.UserId = patient.UserId;

        var doctorRegistration = await host.Sender.Send(
            DoctorRegistrationTestData.CreateValidCommand(),
            CancellationToken.None);

        var doctor = await host.DbContext.Doctors
            .Include(d => d.AvailabilitySlots)
            .SingleAsync(d => d.Id == doctorRegistration.DoctorId);

        var booking = await host.Sender.Send(
            new BookAppointmentCommand(
                doctor.Id,
                doctor.AvailabilitySlots.First().Id,
                DateTime.UtcNow.AddHours(6)),
            CancellationToken.None);

        host.PaymentFailedNotifier.Notifications.Clear();

        var failedAtUtc = DateTime.UtcNow;
        var failureService = host.GetRequiredService<IPaymentFailureService>();
        await failureService.RecordFailureAsync(
            new RecordPaymentFailureRequest(
                patient.Id,
                testCase.AmountMinorUnits,
                "USD",
                PaymentMethod.Card,
                PaymentGatewayType.Flutterwave,
                $"ref_{Guid.NewGuid():N}",
                booking.AppointmentId,
                null,
                null,
                testCase.FailureCode,
                testCase.FailureMessage,
                failedAtUtc),
            CancellationToken.None);

        var appointment = await host.DbContext.Appointments
            .AsNoTracking()
            .SingleAsync(a => a.Id == booking.AppointmentId);

        if (appointment.Status != AppointmentStatus.PendingPayment)
        {
            return false;
        }

        if (appointment.SlotHoldExpiresAtUtc <= failedAtUtc)
        {
            return false;
        }

        var notification = host.PaymentFailedNotifier.Notifications.SingleOrDefault();
        return notification is not null
            && notification.PatientId == patient.Id
            && notification.FailureCode == testCase.FailureCode
            && notification.FailureMessage == testCase.FailureMessage
            && notification.RetentionExpiresAtUtc > failedAtUtc;
    }
}
