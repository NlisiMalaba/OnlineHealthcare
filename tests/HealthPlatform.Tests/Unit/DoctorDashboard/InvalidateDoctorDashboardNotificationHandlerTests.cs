using HealthPlatform.Application.Appointments;
using HealthPlatform.Application.Appointments.Notifications;
using HealthPlatform.Application.DoctorDashboard;
using HealthPlatform.Application.DoctorDashboard.EventHandlers;
using HealthPlatform.Application.Prescriptions;
using HealthPlatform.Application.Prescriptions.Notifications;
using HealthPlatform.Application.Telemedicine.Notifications;
using HealthPlatform.Domain.Appointments;
using HealthPlatform.Domain.Prescriptions;
using HealthPlatform.Domain.Telemedicine;
using Moq;
using Xunit;

namespace HealthPlatform.Tests.Unit.DoctorDashboard;

public sealed class InvalidateDoctorDashboardNotificationHandlerTests
{
    [Fact]
    public async Task Appointment_confirmed_invalidates_doctor_dashboard_cache()
    {
        var doctorId = Guid.CreateVersion7();
        var cache = new Mock<IDoctorDashboardCache>();
        var handler = new InvalidateDoctorDashboardOnAppointmentConfirmedNotificationHandler(cache.Object);

        await handler.Handle(
            new AppointmentConfirmedNotification(
                Guid.CreateVersion7(),
                Guid.CreateVersion7(),
                doctorId,
                DateTime.UtcNow.AddDays(1),
                DateTime.UtcNow,
                DateTime.UtcNow),
            CancellationToken.None);

        cache.Verify(c => c.InvalidateAsync(doctorId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Appointment_completed_invalidates_doctor_dashboard_cache()
    {
        var doctorId = Guid.CreateVersion7();
        var cache = new Mock<IDoctorDashboardCache>();
        var handler = new InvalidateDoctorDashboardOnAppointmentCompletedNotificationHandler(cache.Object);

        await handler.Handle(
            new AppointmentCompletedNotification(
                Guid.CreateVersion7(),
                Guid.CreateVersion7(),
                doctorId,
                DateTime.UtcNow,
                DateTime.UtcNow),
            CancellationToken.None);

        cache.Verify(c => c.InvalidateAsync(doctorId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Appointment_cancelled_invalidates_doctor_dashboard_cache()
    {
        var doctorId = Guid.CreateVersion7();
        var cache = new Mock<IDoctorDashboardCache>();
        var handler = new InvalidateDoctorDashboardOnAppointmentCancelledNotificationHandler(cache.Object);

        await handler.Handle(
            new AppointmentCancelledNotification(
                Guid.CreateVersion7(),
                Guid.CreateVersion7(),
                doctorId,
                Guid.CreateVersion7(),
                DateTime.UtcNow.AddDays(1),
                DateTime.UtcNow,
                true,
                DateTime.UtcNow),
            CancellationToken.None);

        cache.Verify(c => c.InvalidateAsync(doctorId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Payment_completed_resolves_doctor_and_invalidates_cache()
    {
        var doctorId = Guid.CreateVersion7();
        var appointmentId = Guid.CreateVersion7();
        var appointment = Appointment.CreatePendingPayment(
            Guid.CreateVersion7(),
            doctorId,
            Guid.CreateVersion7(),
            ConsultationType.General,
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddMinutes(10));
        appointment.ConfirmOnPayment(DateTime.UtcNow);

        var appointmentRepository = new Mock<IAppointmentRepository>();
        appointmentRepository
            .Setup(r => r.GetByIdAsync(appointmentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(appointment);

        var cache = new Mock<IDoctorDashboardCache>();
        var handler = new InvalidateDoctorDashboardOnPaymentCompletedNotificationHandler(
            appointmentRepository.Object,
            cache.Object);

        await handler.Handle(
            new PaymentCompletedNotification(appointmentId, Guid.CreateVersion7(), DateTime.UtcNow),
            CancellationToken.None);

        cache.Verify(c => c.InvalidateAsync(doctorId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Telemedicine_session_ended_invalidates_doctor_dashboard_cache()
    {
        var doctorId = Guid.CreateVersion7();
        var cache = new Mock<IDoctorDashboardCache>();
        var handler = new InvalidateDoctorDashboardOnTelemedicineSessionEndedNotificationHandler(cache.Object);

        await handler.Handle(
            new TelemedicineSessionEndedNotification(
                Guid.CreateVersion7(),
                Guid.CreateVersion7(),
                Guid.CreateVersion7(),
                doctorId,
                TelemedicineSessionMode.Video,
                600,
                DateTime.UtcNow.AddMinutes(-10),
                DateTime.UtcNow,
                false,
                DateTime.UtcNow),
            CancellationToken.None);

        cache.Verify(c => c.InvalidateAsync(doctorId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Prescription_dispensed_resolves_doctor_and_invalidates_cache()
    {
        var doctorId = Guid.CreateVersion7();
        var prescriptionId = Guid.CreateVersion7();
        var prescription = Prescription.Issue(
            doctorId,
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            "Ibuprofen",
            "200mg",
            "Every 8 hours",
            3,
            null,
            null,
            null,
            DateTime.UtcNow);

        var prescriptionRepository = new Mock<IPrescriptionRepository>();
        prescriptionRepository
            .Setup(r => r.GetByIdAsync(prescriptionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(prescription);

        var cache = new Mock<IDoctorDashboardCache>();
        var handler = new InvalidateDoctorDashboardOnPrescriptionDispensedNotificationHandler(
            prescriptionRepository.Object,
            cache.Object);

        await handler.Handle(
            new PrescriptionDispensedNotification(
                prescriptionId,
                prescription.PatientId,
                prescription.MedicationName,
                prescription.Dosage,
                prescription.Frequency,
                prescription.DurationDays,
                DateTime.UtcNow,
                DateTime.UtcNow),
            CancellationToken.None);

        cache.Verify(c => c.InvalidateAsync(doctorId, It.IsAny<CancellationToken>()), Times.Once);
    }
}
