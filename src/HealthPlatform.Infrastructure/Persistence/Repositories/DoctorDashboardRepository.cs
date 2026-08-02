using HealthPlatform.Application.DoctorDashboard;
using HealthPlatform.Domain.Appointments;
using HealthPlatform.Domain.Prescriptions;
using Microsoft.EntityFrameworkCore;

namespace HealthPlatform.Infrastructure.Persistence.Repositories;

public sealed class DoctorDashboardRepository(ApplicationDbContext db) : IDoctorDashboardRepository
{
    public async Task<DoctorDashboardReadModel> GetDashboardAsync(
        Guid doctorId,
        DateTime asOfUtc,
        CancellationToken ct)
    {
        var upcoming = await LoadUpcomingAppointmentsAsync(doctorId, asOfUtc, ct);
        var recent = await LoadRecentConsultationsAsync(doctorId, ct);
        var pending = await LoadPendingPrescriptionsAsync(doctorId, ct);
        var patients = await LoadPatientsAsync(doctorId, ct);
        var activePrescriptions = await LoadActivePrescriptionsAsync(doctorId, ct);

        return new DoctorDashboardReadModel(upcoming, recent, pending, patients, activePrescriptions);
    }

    private async Task<IReadOnlyList<DoctorUpcomingAppointmentReadModel>> LoadUpcomingAppointmentsAsync(
        Guid doctorId,
        DateTime asOfUtc,
        CancellationToken ct) =>
        await (
            from appointment in db.Appointments.AsNoTracking()
            join patient in db.Patients.AsNoTracking() on appointment.PatientId equals patient.Id
            where appointment.DoctorId == doctorId
                && appointment.Status == AppointmentStatus.Confirmed
                && appointment.ScheduledAtUtc >= asOfUtc
            orderby appointment.ScheduledAtUtc
            select new DoctorUpcomingAppointmentReadModel(
                appointment.Id,
                appointment.PatientId,
                patient.FullName,
                appointment.ScheduledAtUtc,
                appointment.ConsultationType,
                appointment.Status))
            .Take(DoctorDashboardPolicies.UpcomingAppointmentsLimit)
            .ToListAsync(ct);

    private async Task<IReadOnlyList<DoctorRecentConsultationReadModel>> LoadRecentConsultationsAsync(
        Guid doctorId,
        CancellationToken ct) =>
        await (
            from appointment in db.Appointments.AsNoTracking()
            join patient in db.Patients.AsNoTracking() on appointment.PatientId equals patient.Id
            where appointment.DoctorId == doctorId
                && appointment.Status == AppointmentStatus.Completed
                && appointment.CompletedAtUtc != null
            orderby appointment.CompletedAtUtc descending
            select new DoctorRecentConsultationReadModel(
                appointment.Id,
                appointment.PatientId,
                patient.FullName,
                appointment.CompletedAtUtc!.Value,
                appointment.ConsultationType))
            .Take(DoctorDashboardPolicies.RecentConsultationsLimit)
            .ToListAsync(ct);

    private async Task<IReadOnlyList<DoctorPendingPrescriptionReadModel>> LoadPendingPrescriptionsAsync(
        Guid doctorId,
        CancellationToken ct) =>
        await (
            from prescription in db.Prescriptions.AsNoTracking()
            join patient in db.Patients.AsNoTracking() on prescription.PatientId equals patient.Id
            where prescription.DoctorId == doctorId
                && prescription.Status == PrescriptionStatus.Active
            orderby prescription.IssuedAtUtc descending
            select new DoctorPendingPrescriptionReadModel(
                prescription.Id,
                prescription.PatientId,
                patient.FullName,
                prescription.MedicationName,
                prescription.Dosage,
                prescription.Frequency,
                prescription.IssuedAtUtc,
                prescription.ExpiresAtUtc))
            .Take(DoctorDashboardPolicies.PendingPrescriptionsLimit)
            .ToListAsync(ct);

    private async Task<IReadOnlyList<DoctorPatientListItemReadModel>> LoadPatientsAsync(
        Guid doctorId,
        CancellationToken ct)
    {
        var patientIds = await db.Appointments
            .AsNoTracking()
            .Where(appointment => appointment.DoctorId == doctorId)
            .Select(appointment => appointment.PatientId)
            .Distinct()
            .Take(DoctorDashboardPolicies.PatientListLimit)
            .ToListAsync(ct);

        if (patientIds.Count == 0)
        {
            return [];
        }

        var patients = await db.Patients
            .AsNoTracking()
            .Where(patient => patientIds.Contains(patient.Id))
            .Select(patient => new { patient.Id, patient.FullName })
            .ToListAsync(ct);

        var lastConsultations = await db.Appointments
            .AsNoTracking()
            .Where(appointment => appointment.DoctorId == doctorId
                && patientIds.Contains(appointment.PatientId)
                && appointment.Status == AppointmentStatus.Completed
                && appointment.CompletedAtUtc != null)
            .GroupBy(appointment => appointment.PatientId)
            .Select(group => new
            {
                PatientId = group.Key,
                LastConsultationAtUtc = group.Max(appointment => appointment.CompletedAtUtc)
            })
            .ToListAsync(ct);

        var lastByPatient = lastConsultations.ToDictionary(
            item => item.PatientId,
            item => item.LastConsultationAtUtc);

        return patients
            .OrderBy(patient => patient.FullName)
            .Select(patient => new DoctorPatientListItemReadModel(
                patient.Id,
                patient.FullName,
                lastByPatient.GetValueOrDefault(patient.Id)))
            .ToList();
    }

    private async Task<IReadOnlyList<DoctorActivePrescriptionReadModel>> LoadActivePrescriptionsAsync(
        Guid doctorId,
        CancellationToken ct) =>
        await db.Prescriptions
            .AsNoTracking()
            .Where(prescription => prescription.DoctorId == doctorId
                && prescription.Status == PrescriptionStatus.Active)
            .OrderBy(prescription => prescription.MedicationName)
            .Select(prescription => new DoctorActivePrescriptionReadModel(
                prescription.Id,
                prescription.PatientId,
                prescription.MedicationName,
                prescription.ExpiresAtUtc))
            .ToListAsync(ct);
}
