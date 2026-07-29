namespace HealthPlatform.Domain.Appointments;

public sealed class AppointmentNotCompletableException(AppointmentStatus status)
    : InvalidOperationException($"Appointment cannot be marked complete while in status '{status}'.");
