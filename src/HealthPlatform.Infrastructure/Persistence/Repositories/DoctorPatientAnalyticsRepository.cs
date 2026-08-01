using HealthPlatform.Application.DoctorDashboard;
using HealthPlatform.Domain.Appointments;
using Microsoft.EntityFrameworkCore;

namespace HealthPlatform.Infrastructure.Persistence.Repositories;

public sealed class DoctorPatientAnalyticsRepository(ApplicationDbContext db) : IDoctorPatientAnalyticsRepository
{
    public async Task<DoctorPatientAnalyticsReadModel> GetPatientAnalyticsAsync(
        Guid doctorId,
        DateTime fromUtcInclusive,
        DateTime toUtcExclusive,
        CancellationToken ct)
    {
        var totalActivePatients = await CountActivePatientsAsync(doctorId, ct);
        var newPatientsByPeriod = await LoadNewPatientsByPeriodAsync(
            doctorId,
            fromUtcInclusive,
            toUtcExclusive,
            ct);
        var consultationFrequency = await LoadConsultationFrequencyAsync(
            doctorId,
            fromUtcInclusive,
            toUtcExclusive,
            ct);

        return new DoctorPatientAnalyticsReadModel(
            totalActivePatients,
            newPatientsByPeriod,
            consultationFrequency);
    }

    private Task<int> CountActivePatientsAsync(Guid doctorId, CancellationToken ct) =>
        db.Appointments
            .AsNoTracking()
            .Where(appointment => appointment.DoctorId == doctorId
                && (appointment.Status == AppointmentStatus.Confirmed
                    || appointment.Status == AppointmentStatus.Completed))
            .Select(appointment => appointment.PatientId)
            .Distinct()
            .CountAsync(ct);

    private async Task<IReadOnlyList<DoctorNewPatientsByPeriodReadModel>> LoadNewPatientsByPeriodAsync(
        Guid doctorId,
        DateTime fromUtcInclusive,
        DateTime toUtcExclusive,
        CancellationToken ct)
    {
        var firstAppointmentDates = await db.Appointments
            .AsNoTracking()
            .Where(appointment => appointment.DoctorId == doctorId
                && (appointment.Status == AppointmentStatus.Confirmed
                    || appointment.Status == AppointmentStatus.Completed))
            .GroupBy(appointment => appointment.PatientId)
            .Select(group => group.Min(appointment => appointment.ScheduledAtUtc))
            .ToListAsync(ct);

        return firstAppointmentDates
            .Where(firstAt => firstAt >= fromUtcInclusive && firstAt < toUtcExclusive)
            .GroupBy(firstAt => DateOnly.FromDateTime(firstAt))
            .OrderBy(group => group.Key)
            .Select(group => new DoctorNewPatientsByPeriodReadModel(group.Key, group.Count()))
            .ToList();
    }

    private async Task<IReadOnlyList<DoctorConsultationFrequencyReadModel>> LoadConsultationFrequencyAsync(
        Guid doctorId,
        DateTime fromUtcInclusive,
        DateTime toUtcExclusive,
        CancellationToken ct)
    {
        var completedAtValues = await db.Appointments
            .AsNoTracking()
            .Where(appointment => appointment.DoctorId == doctorId
                && appointment.Status == AppointmentStatus.Completed
                && appointment.CompletedAtUtc != null
                && appointment.CompletedAtUtc >= fromUtcInclusive
                && appointment.CompletedAtUtc < toUtcExclusive)
            .Select(appointment => appointment.CompletedAtUtc!.Value)
            .ToListAsync(ct);

        return completedAtValues
            .GroupBy(completedAt => DateOnly.FromDateTime(completedAt))
            .OrderBy(group => group.Key)
            .Select(group => new DoctorConsultationFrequencyReadModel(group.Key, group.Count()))
            .ToList();
    }
}
