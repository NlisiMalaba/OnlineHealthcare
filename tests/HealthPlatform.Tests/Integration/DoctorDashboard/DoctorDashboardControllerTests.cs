using System.Text;
using HealthPlatform.API.Controllers;
using HealthPlatform.Application.Appointments.BookAppointment;
using HealthPlatform.Application.Appointments.EventHandlers;
using HealthPlatform.Application.Appointments.Notifications;
using HealthPlatform.Application.DoctorDashboard;
using HealthPlatform.Application.Identity.RegisterPatient;
using HealthPlatform.Application.Identity.VerifyDoctorLicense;
using HealthPlatform.Application.Outbox;
using HealthPlatform.Application.Prescriptions.CreatePrescription;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.Payments;
using HealthPlatform.Tests.Support;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Integration.DoctorDashboard;

public sealed class DoctorDashboardControllerTests : IAsyncLifetime
{
    private PatientRegistrationTestHost _host = null!;

    public async Task InitializeAsync()
    {
        _host = new PatientRegistrationTestHost();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task GetDashboardAsync_returns_upcoming_appointments_pending_prescriptions_and_patient_list()
    {
        var doctorRegistration = await _host.Sender.Send(
            DoctorRegistrationTestData.CreateValidCommand(),
            CancellationToken.None);
        await _host.Sender.Send(
            new VerifyDoctorLicenseCommand(doctorRegistration.DoctorId),
            CancellationToken.None);

        var doctor = await _host.DbContext.Doctors
            .Include(d => d.AvailabilitySlots)
            .SingleAsync(d => d.Id == doctorRegistration.DoctorId);

        await _host.Sender.Send(
            new RegisterPatientCommand(
                PatientAuthProvider.Email,
                "Dashboard Patient",
                null,
                $"dashboard-patient-{Guid.CreateVersion7():N}@example.com",
                PatientRegistrationTestHost.ValidPassword,
                null),
            CancellationToken.None);

        var patient = await _host.DbContext.Patients.OrderByDescending(p => p.CreatedAtUtc).FirstAsync();
        _host.CurrentUser.UserId = patient.UserId;

        var booking = await _host.Sender.Send(
            new BookAppointmentCommand(
                doctor.Id,
                doctor.AvailabilitySlots.Single().Id,
                DateTime.UtcNow.AddDays(1)),
            CancellationToken.None);

        await new ConfirmAppointmentOnPaymentCompletedNotificationHandler(
            _host.GetRequiredService<Application.Appointments.IAppointmentRepository>(),
            _host.GetRequiredService<IOutboxRepository>(),
            _host.GetRequiredService<IDomainEventPublisher>())
            .Handle(
                new PaymentCompletedNotification(booking.AppointmentId, Guid.CreateVersion7(), DateTime.UtcNow),
                CancellationToken.None);

        _host.CurrentUser.UserId = doctor.UserId;
        var prescription = await _host.Sender.Send(
            new CreatePrescriptionCommand(
                patient.Id,
                "Amoxicillin",
                "500mg",
                "Twice daily",
                7,
                null,
                null,
                booking.AppointmentId),
            CancellationToken.None);

        var controller = new DoctorDashboardController(_host.Sender);
        var result = await controller.GetDashboardAsync(CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var dashboard = Assert.IsType<DoctorDashboardDto>(ok.Value);

        Assert.Single(dashboard.UpcomingAppointments);
        Assert.Equal(booking.AppointmentId, dashboard.UpcomingAppointments[0].AppointmentId);
        Assert.Equal(patient.Id, dashboard.UpcomingAppointments[0].PatientId);
        Assert.Equal("Dashboard Patient", dashboard.UpcomingAppointments[0].PatientName);
        Assert.Equal("confirmed", dashboard.UpcomingAppointments[0].Status);

        Assert.Empty(dashboard.RecentConsultations);

        Assert.Single(dashboard.PendingPrescriptions);
        Assert.Equal(prescription.Id, dashboard.PendingPrescriptions[0].PrescriptionId);
        Assert.Equal("Amoxicillin", dashboard.PendingPrescriptions[0].MedicationName);

        Assert.Single(dashboard.Patients);
        Assert.Equal(patient.Id, dashboard.Patients[0].PatientId);
        Assert.Equal("Dashboard Patient", dashboard.Patients[0].PatientName);
        Assert.Null(dashboard.Patients[0].LastConsultationAtUtc);
        Assert.Single(dashboard.Patients[0].ActivePrescriptions);
        Assert.Equal(prescription.Id, dashboard.Patients[0].ActivePrescriptions[0].PrescriptionId);

        Assert.True(dashboard.FreshUntilUtc - dashboard.GeneratedAtUtc
            <= TimeSpan.FromMinutes(DoctorDashboardPolicies.MaxStalenessMinutes));
    }

    [Fact]
    public async Task GetDashboardAsync_includes_recent_consultations_after_appointment_completion()
    {
        var doctorRegistration = await _host.Sender.Send(
            DoctorRegistrationTestData.CreateValidCommand(),
            CancellationToken.None);
        await _host.Sender.Send(
            new VerifyDoctorLicenseCommand(doctorRegistration.DoctorId),
            CancellationToken.None);

        var doctor = await _host.DbContext.Doctors
            .Include(d => d.AvailabilitySlots)
            .SingleAsync(d => d.Id == doctorRegistration.DoctorId);

        await _host.Sender.Send(
            new RegisterPatientCommand(
                PatientAuthProvider.Email,
                "Recent Consult Patient",
                null,
                $"recent-consult-{Guid.CreateVersion7():N}@example.com",
                PatientRegistrationTestHost.ValidPassword,
                null),
            CancellationToken.None);

        var patient = await _host.DbContext.Patients.OrderByDescending(p => p.CreatedAtUtc).FirstAsync();
        _host.CurrentUser.UserId = patient.UserId;

        var booking = await _host.Sender.Send(
            new BookAppointmentCommand(
                doctor.Id,
                doctor.AvailabilitySlots.Single().Id,
                DateTime.UtcNow.AddDays(1)),
            CancellationToken.None);

        await new ConfirmAppointmentOnPaymentCompletedNotificationHandler(
            _host.GetRequiredService<Application.Appointments.IAppointmentRepository>(),
            _host.GetRequiredService<IOutboxRepository>(),
            _host.GetRequiredService<IDomainEventPublisher>())
            .Handle(
                new PaymentCompletedNotification(booking.AppointmentId, Guid.CreateVersion7(), DateTime.UtcNow),
                CancellationToken.None);

        var appointment = await _host.DbContext.Appointments.SingleAsync(a => a.Id == booking.AppointmentId);
        Assert.True(appointment.TryMarkComplete(DateTime.UtcNow));
        await _host.DbContext.SaveChangesAsync();

        _host.CurrentUser.UserId = doctor.UserId;
        var controller = new DoctorDashboardController(_host.Sender);
        var result = await controller.GetDashboardAsync(CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var dashboard = Assert.IsType<DoctorDashboardDto>(ok.Value);

        Assert.Empty(dashboard.UpcomingAppointments);
        Assert.Single(dashboard.RecentConsultations);
        Assert.Equal(booking.AppointmentId, dashboard.RecentConsultations[0].AppointmentId);
        Assert.Equal("Recent Consult Patient", dashboard.RecentConsultations[0].PatientName);

        Assert.Single(dashboard.Patients);
        Assert.NotNull(dashboard.Patients[0].LastConsultationAtUtc);
    }

    [Fact]
    public async Task GetRevenueAnalyticsAsync_returns_total_period_and_consultation_type_earnings()
    {
        var doctorRegistration = await _host.Sender.Send(
            DoctorRegistrationTestData.CreateValidCommand(),
            CancellationToken.None);
        await _host.Sender.Send(
            new VerifyDoctorLicenseCommand(doctorRegistration.DoctorId),
            CancellationToken.None);

        var doctor = await _host.DbContext.Doctors
            .Include(d => d.AvailabilitySlots)
            .SingleAsync(d => d.Id == doctorRegistration.DoctorId);

        await _host.Sender.Send(
            new RegisterPatientCommand(
                PatientAuthProvider.Email,
                "Revenue Patient",
                null,
                $"revenue-patient-{Guid.CreateVersion7():N}@example.com",
                PatientRegistrationTestHost.ValidPassword,
                null),
            CancellationToken.None);

        var patient = await _host.DbContext.Patients.OrderByDescending(p => p.CreatedAtUtc).FirstAsync();
        _host.CurrentUser.UserId = patient.UserId;

        var booking = await _host.Sender.Send(
            new BookAppointmentCommand(
                doctor.Id,
                doctor.AvailabilitySlots.Single().Id,
                DateTime.UtcNow.AddDays(1)),
            CancellationToken.None);

        await new ConfirmAppointmentOnPaymentCompletedNotificationHandler(
            _host.GetRequiredService<Application.Appointments.IAppointmentRepository>(),
            _host.GetRequiredService<IOutboxRepository>(),
            _host.GetRequiredService<IDomainEventPublisher>())
            .Handle(
                new PaymentCompletedNotification(booking.AppointmentId, Guid.CreateVersion7(), DateTime.UtcNow),
                CancellationToken.None);

        var completedAtUtc = new DateTime(2026, 7, 15, 10, 0, 0, DateTimeKind.Utc);
        var payment = Payment.RecordCompletion(
            patient.Id,
            7500,
            "USD",
            PaymentMethod.Card,
            PaymentGatewayType.Stripe,
            $"ref-{Guid.CreateVersion7():N}",
            booking.AppointmentId,
            null,
            null,
            completedAtUtc);
        _host.DbContext.Payments.Add(payment);
        await _host.DbContext.SaveChangesAsync();

        _host.CurrentUser.UserId = doctor.UserId;
        var controller = new DoctorDashboardController(_host.Sender);
        var result = await controller.GetRevenueAnalyticsAsync(
            new DateOnly(2026, 7, 1),
            new DateOnly(2026, 7, 31),
            CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var analytics = Assert.IsType<DoctorRevenueAnalyticsDto>(ok.Value);

        Assert.Equal(new DateOnly(2026, 7, 1), analytics.From);
        Assert.Equal(new DateOnly(2026, 7, 31), analytics.To);
        Assert.Single(analytics.TotalEarnings);
        Assert.Equal("USD", analytics.TotalEarnings[0].Currency);
        Assert.Equal(7500, analytics.TotalEarnings[0].TotalAmountMinorUnits);
        Assert.Equal(1, analytics.TotalEarnings[0].CompletedPaymentCount);

        Assert.Single(analytics.EarningsByPeriod);
        Assert.Equal(new DateOnly(2026, 7, 15), analytics.EarningsByPeriod[0].PeriodDate);
        Assert.Equal(7500, analytics.EarningsByPeriod[0].TotalAmountMinorUnits);

        Assert.Single(analytics.EarningsByConsultationType);
        Assert.Equal("general", analytics.EarningsByConsultationType[0].ConsultationType);
        Assert.Equal(7500, analytics.EarningsByConsultationType[0].TotalAmountMinorUnits);
    }

    [Fact]
    public async Task GetPatientAnalyticsAsync_returns_active_patients_new_patients_and_consultation_frequency()
    {
        var doctorRegistration = await _host.Sender.Send(
            DoctorRegistrationTestData.CreateValidCommand(),
            CancellationToken.None);
        await _host.Sender.Send(
            new VerifyDoctorLicenseCommand(doctorRegistration.DoctorId),
            CancellationToken.None);

        var doctor = await _host.DbContext.Doctors
            .Include(d => d.AvailabilitySlots)
            .SingleAsync(d => d.Id == doctorRegistration.DoctorId);

        await _host.Sender.Send(
            new RegisterPatientCommand(
                PatientAuthProvider.Email,
                "Analytics Patient",
                null,
                $"analytics-patient-{Guid.CreateVersion7():N}@example.com",
                PatientRegistrationTestHost.ValidPassword,
                null),
            CancellationToken.None);

        var patient = await _host.DbContext.Patients.OrderByDescending(p => p.CreatedAtUtc).FirstAsync();
        _host.CurrentUser.UserId = patient.UserId;

        var scheduledAtUtc = DateTime.UtcNow.AddDays(1);
        var booking = await _host.Sender.Send(
            new BookAppointmentCommand(
                doctor.Id,
                doctor.AvailabilitySlots.Single().Id,
                scheduledAtUtc),
            CancellationToken.None);

        await new ConfirmAppointmentOnPaymentCompletedNotificationHandler(
            _host.GetRequiredService<Application.Appointments.IAppointmentRepository>(),
            _host.GetRequiredService<IOutboxRepository>(),
            _host.GetRequiredService<IDomainEventPublisher>())
            .Handle(
                new PaymentCompletedNotification(booking.AppointmentId, Guid.CreateVersion7(), DateTime.UtcNow),
                CancellationToken.None);

        var appointment = await _host.DbContext.Appointments.SingleAsync(a => a.Id == booking.AppointmentId);
        var completedAtUtc = DateTime.UtcNow;
        Assert.True(appointment.TryMarkComplete(completedAtUtc));
        await _host.DbContext.SaveChangesAsync();

        var from = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1));
        var to = DateOnly.FromDateTime(scheduledAtUtc.AddDays(1));

        _host.CurrentUser.UserId = doctor.UserId;
        var controller = new DoctorDashboardController(_host.Sender);
        var result = await controller.GetPatientAnalyticsAsync(from, to, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var analytics = Assert.IsType<DoctorPatientAnalyticsDto>(ok.Value);

        Assert.Equal(from, analytics.From);
        Assert.Equal(to, analytics.To);
        Assert.Equal(1, analytics.TotalActivePatients);

        Assert.Single(analytics.NewPatientsByPeriod);
        Assert.Equal(DateOnly.FromDateTime(scheduledAtUtc), analytics.NewPatientsByPeriod[0].PeriodDate);
        Assert.Equal(1, analytics.NewPatientsByPeriod[0].NewPatientCount);

        Assert.Single(analytics.ConsultationFrequency);
        Assert.Equal(DateOnly.FromDateTime(completedAtUtc), analytics.ConsultationFrequency[0].PeriodDate);
        Assert.Equal(1, analytics.ConsultationFrequency[0].ConsultationCount);
    }

    [Fact]
    public async Task ExportAnalyticsAsync_returns_revenue_csv_for_doctor_payments()
    {
        var doctorRegistration = await _host.Sender.Send(
            DoctorRegistrationTestData.CreateValidCommand(),
            CancellationToken.None);
        await _host.Sender.Send(
            new VerifyDoctorLicenseCommand(doctorRegistration.DoctorId),
            CancellationToken.None);

        var doctor = await _host.DbContext.Doctors
            .Include(d => d.AvailabilitySlots)
            .SingleAsync(d => d.Id == doctorRegistration.DoctorId);

        await _host.Sender.Send(
            new RegisterPatientCommand(
                PatientAuthProvider.Email,
                "Export Patient",
                null,
                $"export-patient-{Guid.CreateVersion7():N}@example.com",
                PatientRegistrationTestHost.ValidPassword,
                null),
            CancellationToken.None);

        var patient = await _host.DbContext.Patients.OrderByDescending(p => p.CreatedAtUtc).FirstAsync();
        _host.CurrentUser.UserId = patient.UserId;

        var booking = await _host.Sender.Send(
            new BookAppointmentCommand(
                doctor.Id,
                doctor.AvailabilitySlots.Single().Id,
                DateTime.UtcNow.AddDays(1)),
            CancellationToken.None);

        await new ConfirmAppointmentOnPaymentCompletedNotificationHandler(
            _host.GetRequiredService<Application.Appointments.IAppointmentRepository>(),
            _host.GetRequiredService<IOutboxRepository>(),
            _host.GetRequiredService<IDomainEventPublisher>())
            .Handle(
                new PaymentCompletedNotification(booking.AppointmentId, Guid.CreateVersion7(), DateTime.UtcNow),
                CancellationToken.None);

        var payment = Payment.RecordCompletion(
            patient.Id,
            4200,
            "USD",
            PaymentMethod.Card,
            PaymentGatewayType.Stripe,
            $"ref-{Guid.CreateVersion7():N}",
            booking.AppointmentId,
            null,
            null,
            new DateTime(2026, 7, 20, 9, 0, 0, DateTimeKind.Utc));
        _host.DbContext.Payments.Add(payment);
        await _host.DbContext.SaveChangesAsync();

        _host.CurrentUser.UserId = doctor.UserId;
        var controller = new DoctorDashboardController(_host.Sender);
        var result = await controller.ExportAnalyticsAsync(
            "revenue",
            new DateOnly(2026, 7, 1),
            new DateOnly(2026, 7, 31),
            CancellationToken.None);

        var file = Assert.IsType<FileContentResult>(result);
        Assert.Equal("text/csv", file.ContentType);
        Assert.Equal("doctor-revenue-2026-07-01_2026-07-31.csv", file.FileDownloadName);

        var csv = Encoding.UTF8.GetString(file.FileContents).TrimStart('\uFEFF');
        Assert.Contains("period_date,currency,completed_payment_count,total_amount_minor_units", csv);
        Assert.Contains("2026-07-20,USD,1,4200", csv);
    }

    [Fact]
    public async Task ExportAnalyticsAsync_rejects_unknown_report_type()
    {
        var doctorRegistration = await _host.Sender.Send(
            DoctorRegistrationTestData.CreateValidCommand(),
            CancellationToken.None);
        var doctor = await _host.DbContext.Doctors.SingleAsync(d => d.Id == doctorRegistration.DoctorId);
        _host.CurrentUser.UserId = doctor.UserId;

        var controller = new DoctorDashboardController(_host.Sender);
        var result = await controller.ExportAnalyticsAsync(
            "not-a-report",
            new DateOnly(2026, 7, 1),
            new DateOnly(2026, 7, 31),
            CancellationToken.None);

        Assert.IsType<ObjectResult>(result);
    }
}
