using HealthPlatform.Domain.Appointments;

namespace HealthPlatform.Application.DoctorDashboard;

public sealed record DoctorUpcomingAppointmentReadModel(
    Guid AppointmentId,
    Guid PatientId,
    string PatientName,
    DateTime ScheduledAtUtc,
    ConsultationType ConsultationType,
    AppointmentStatus Status);

public sealed record DoctorRecentConsultationReadModel(
    Guid AppointmentId,
    Guid PatientId,
    string PatientName,
    DateTime CompletedAtUtc,
    ConsultationType ConsultationType);

public sealed record DoctorPendingPrescriptionReadModel(
    Guid PrescriptionId,
    Guid PatientId,
    string PatientName,
    string MedicationName,
    string Dosage,
    string Frequency,
    DateTime IssuedAtUtc,
    DateTime ExpiresAtUtc);

public sealed record DoctorActivePrescriptionReadModel(
    Guid PrescriptionId,
    Guid PatientId,
    string MedicationName,
    DateTime ExpiresAtUtc);

public sealed record DoctorPatientListItemReadModel(
    Guid PatientId,
    string PatientName,
    DateTime? LastConsultationAtUtc);

public sealed record DoctorDashboardReadModel(
    IReadOnlyList<DoctorUpcomingAppointmentReadModel> UpcomingAppointments,
    IReadOnlyList<DoctorRecentConsultationReadModel> RecentConsultations,
    IReadOnlyList<DoctorPendingPrescriptionReadModel> PendingPrescriptions,
    IReadOnlyList<DoctorPatientListItemReadModel> Patients,
    IReadOnlyList<DoctorActivePrescriptionReadModel> ActivePrescriptions);

public sealed record DoctorRevenuePaymentReadModel(
    DateTime CompletedAtUtc,
    string Currency,
    long AmountMinorUnits,
    ConsultationType ConsultationType);

public sealed record DoctorRevenueAnalyticsReadModel(
    IReadOnlyList<DoctorRevenuePaymentReadModel> Payments);

public sealed record DoctorNewPatientsByPeriodReadModel(
    DateOnly PeriodDate,
    int NewPatientCount);

public sealed record DoctorConsultationFrequencyReadModel(
    DateOnly PeriodDate,
    int ConsultationCount);

public sealed record DoctorPatientAnalyticsReadModel(
    int TotalActivePatients,
    IReadOnlyList<DoctorNewPatientsByPeriodReadModel> NewPatientsByPeriod,
    IReadOnlyList<DoctorConsultationFrequencyReadModel> ConsultationFrequency);

