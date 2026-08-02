namespace HealthPlatform.Application.DoctorDashboard;

internal static class DoctorDashboardMappings
{
    public static DoctorUpcomingAppointmentDto ToDto(this DoctorUpcomingAppointmentReadModel item) =>
        new(
            item.AppointmentId,
            item.PatientId,
            item.PatientName,
            item.ScheduledAtUtc,
            item.ConsultationType.ToString().ToLowerInvariant(),
            item.Status.ToString().ToLowerInvariant());

    public static DoctorRecentConsultationDto ToDto(this DoctorRecentConsultationReadModel item) =>
        new(
            item.AppointmentId,
            item.PatientId,
            item.PatientName,
            item.CompletedAtUtc,
            item.ConsultationType.ToString().ToLowerInvariant());

    public static DoctorPendingPrescriptionDto ToDto(this DoctorPendingPrescriptionReadModel item) =>
        new(
            item.PrescriptionId,
            item.PatientId,
            item.PatientName,
            item.MedicationName,
            item.Dosage,
            item.Frequency,
            item.IssuedAtUtc,
            item.ExpiresAtUtc);

    public static DoctorActivePrescriptionSummaryDto ToSummaryDto(this DoctorActivePrescriptionReadModel item) =>
        new(item.PrescriptionId, item.MedicationName, item.ExpiresAtUtc);

    public static DoctorDashboardDto ToDashboardDto(
        this DoctorDashboardReadModel dashboard,
        DateTime generatedAtUtc) =>
        new(
            dashboard.UpcomingAppointments.Select(item => item.ToDto()).ToList(),
            dashboard.RecentConsultations.Select(item => item.ToDto()).ToList(),
            dashboard.PendingPrescriptions.Select(item => item.ToDto()).ToList(),
            BuildPatientList(dashboard),
            generatedAtUtc,
            generatedAtUtc.Add(DoctorDashboardPolicies.CacheTtl));

    public static DoctorRevenueAnalyticsDto ToRevenueAnalyticsDto(
        this DoctorRevenueAnalyticsReadModel analytics,
        DateOnly from,
        DateOnly to) =>
        new(
            from,
            to,
            AggregateTotalEarnings(analytics.Payments),
            AggregateEarningsByPeriod(analytics.Payments),
            AggregateEarningsByConsultationType(analytics.Payments));

    public static DoctorPatientAnalyticsDto ToPatientAnalyticsDto(
        this DoctorPatientAnalyticsReadModel analytics,
        DateOnly from,
        DateOnly to) =>
        new(
            from,
            to,
            analytics.TotalActivePatients,
            analytics.NewPatientsByPeriod
                .Select(row => new DoctorNewPatientsByPeriodDto(row.PeriodDate, row.NewPatientCount))
                .ToList(),
            analytics.ConsultationFrequency
                .Select(row => new DoctorConsultationFrequencyDto(row.PeriodDate, row.ConsultationCount))
                .ToList());

    private static IReadOnlyList<DoctorPatientListItemDto> BuildPatientList(DoctorDashboardReadModel dashboard)
    {
        var prescriptionsByPatient = dashboard.ActivePrescriptions
            .GroupBy(item => item.PatientId)
            .ToDictionary(
                group => group.Key,
                group => (IReadOnlyList<DoctorActivePrescriptionSummaryDto>)group
                    .Select(item => item.ToSummaryDto())
                    .ToList());

        return dashboard.Patients
            .Select(patient => new DoctorPatientListItemDto(
                patient.PatientId,
                patient.PatientName,
                patient.LastConsultationAtUtc,
                prescriptionsByPatient.GetValueOrDefault(patient.PatientId, [])))
            .ToList();
    }

    private static IReadOnlyList<DoctorCurrencyEarningsDto> AggregateTotalEarnings(
        IReadOnlyList<DoctorRevenuePaymentReadModel> payments) =>
        payments
            .GroupBy(payment => payment.Currency)
            .OrderBy(group => group.Key, StringComparer.Ordinal)
            .Select(group => new DoctorCurrencyEarningsDto(
                group.Key,
                group.Sum(payment => payment.AmountMinorUnits),
                group.Count()))
            .ToList();

    private static IReadOnlyList<DoctorPeriodEarningsDto> AggregateEarningsByPeriod(
        IReadOnlyList<DoctorRevenuePaymentReadModel> payments) =>
        payments
            .GroupBy(payment => new
            {
                PeriodDate = DateOnly.FromDateTime(payment.CompletedAtUtc),
                payment.Currency
            })
            .OrderBy(group => group.Key.PeriodDate)
            .ThenBy(group => group.Key.Currency, StringComparer.Ordinal)
            .Select(group => new DoctorPeriodEarningsDto(
                group.Key.PeriodDate,
                group.Key.Currency,
                group.Sum(payment => payment.AmountMinorUnits),
                group.Count()))
            .ToList();

    private static IReadOnlyList<DoctorConsultationTypeEarningsDto> AggregateEarningsByConsultationType(
        IReadOnlyList<DoctorRevenuePaymentReadModel> payments) =>
        payments
            .GroupBy(payment => new
            {
                ConsultationType = payment.ConsultationType.ToString().ToLowerInvariant(),
                payment.Currency
            })
            .OrderBy(group => group.Key.ConsultationType, StringComparer.Ordinal)
            .ThenBy(group => group.Key.Currency, StringComparer.Ordinal)
            .Select(group => new DoctorConsultationTypeEarningsDto(
                group.Key.ConsultationType,
                group.Key.Currency,
                group.Sum(payment => payment.AmountMinorUnits),
                group.Count()))
            .ToList();
}
