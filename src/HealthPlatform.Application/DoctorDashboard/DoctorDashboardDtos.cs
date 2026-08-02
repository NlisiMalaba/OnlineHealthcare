namespace HealthPlatform.Application.DoctorDashboard;

public sealed record DoctorUpcomingAppointmentDto(
    Guid AppointmentId,
    Guid PatientId,
    string PatientName,
    DateTime ScheduledAtUtc,
    string ConsultationType,
    string Status);

public sealed record DoctorRecentConsultationDto(
    Guid AppointmentId,
    Guid PatientId,
    string PatientName,
    DateTime CompletedAtUtc,
    string ConsultationType);

public sealed record DoctorPendingPrescriptionDto(
    Guid PrescriptionId,
    Guid PatientId,
    string PatientName,
    string MedicationName,
    string Dosage,
    string Frequency,
    DateTime IssuedAtUtc,
    DateTime ExpiresAtUtc);

public sealed record DoctorActivePrescriptionSummaryDto(
    Guid PrescriptionId,
    string MedicationName,
    DateTime ExpiresAtUtc);

public sealed record DoctorPatientListItemDto(
    Guid PatientId,
    string PatientName,
    DateTime? LastConsultationAtUtc,
    IReadOnlyList<DoctorActivePrescriptionSummaryDto> ActivePrescriptions);

public sealed record DoctorDashboardDto(
    IReadOnlyList<DoctorUpcomingAppointmentDto> UpcomingAppointments,
    IReadOnlyList<DoctorRecentConsultationDto> RecentConsultations,
    IReadOnlyList<DoctorPendingPrescriptionDto> PendingPrescriptions,
    IReadOnlyList<DoctorPatientListItemDto> Patients,
    DateTime GeneratedAtUtc,
    DateTime FreshUntilUtc);

public sealed record DoctorCurrencyEarningsDto(
    string Currency,
    long TotalAmountMinorUnits,
    int CompletedPaymentCount);

public sealed record DoctorPeriodEarningsDto(
    DateOnly PeriodDate,
    string Currency,
    long TotalAmountMinorUnits,
    int CompletedPaymentCount);

public sealed record DoctorConsultationTypeEarningsDto(
    string ConsultationType,
    string Currency,
    long TotalAmountMinorUnits,
    int CompletedPaymentCount);

public sealed record DoctorRevenueAnalyticsDto(
    DateOnly From,
    DateOnly To,
    IReadOnlyList<DoctorCurrencyEarningsDto> TotalEarnings,
    IReadOnlyList<DoctorPeriodEarningsDto> EarningsByPeriod,
    IReadOnlyList<DoctorConsultationTypeEarningsDto> EarningsByConsultationType);

public sealed record DoctorNewPatientsByPeriodDto(
    DateOnly PeriodDate,
    int NewPatientCount);

public sealed record DoctorConsultationFrequencyDto(
    DateOnly PeriodDate,
    int ConsultationCount);

public sealed record DoctorPatientAnalyticsDto(
    DateOnly From,
    DateOnly To,
    int TotalActivePatients,
    IReadOnlyList<DoctorNewPatientsByPeriodDto> NewPatientsByPeriod,
    IReadOnlyList<DoctorConsultationFrequencyDto> ConsultationFrequency);
