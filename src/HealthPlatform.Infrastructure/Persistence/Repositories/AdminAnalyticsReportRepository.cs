using HealthPlatform.Application.Admin.Analytics;
using HealthPlatform.Domain.Appointments;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.Payments;
using Microsoft.EntityFrameworkCore;

namespace HealthPlatform.Infrastructure.Persistence.Repositories;

public sealed class AdminAnalyticsReportRepository(ApplicationDbContext db) : IAdminAnalyticsReportRepository
{
    public async Task<IReadOnlyList<ConsultationVolumeRow>> GetConsultationVolumesAsync(
        DateTime fromUtcInclusive,
        DateTime toUtcExclusive,
        CancellationToken ct)
    {
        var appointments = await db.Appointments
            .AsNoTracking()
            .Where(appointment => appointment.ScheduledAtUtc >= fromUtcInclusive
                && appointment.ScheduledAtUtc < toUtcExclusive
                && appointment.Status != AppointmentStatus.PendingPayment)
            .Select(appointment => new
            {
                appointment.ScheduledAtUtc,
                appointment.Status,
                appointment.ConsultationType,
                appointment.SlotId
            })
            .ToListAsync(ct);

        var slotIds = appointments.Select(appointment => appointment.SlotId).Distinct().ToList();
        var slotTypes = await db.DoctorAvailabilitySlots
            .AsNoTracking()
            .Where(slot => slotIds.Contains(slot.Id))
            .ToDictionaryAsync(slot => slot.Id, slot => slot.AppointmentType, ct);

        return appointments
            .GroupBy(appointment => new
            {
                PeriodDate = DateOnly.FromDateTime(appointment.ScheduledAtUtc),
                Status = appointment.Status.ToString().ToLowerInvariant(),
                ConsultationType = appointment.ConsultationType.ToString().ToLowerInvariant(),
                AppointmentType = (slotTypes.TryGetValue(appointment.SlotId, out var type)
                        ? type
                        : DoctorAppointmentType.Both)
                    .ToString()
                    .ToLowerInvariant()
            })
            .OrderBy(group => group.Key.PeriodDate)
            .ThenBy(group => group.Key.Status, StringComparer.Ordinal)
            .ThenBy(group => group.Key.ConsultationType, StringComparer.Ordinal)
            .Select(group => new ConsultationVolumeRow(
                group.Key.PeriodDate,
                group.Key.Status,
                group.Key.ConsultationType,
                group.Key.AppointmentType,
                group.Count()))
            .ToList();
    }

    public async Task<IReadOnlyList<RevenueRow>> GetRevenueAsync(
        DateTime fromUtcInclusive,
        DateTime toUtcExclusive,
        CancellationToken ct)
    {
        var payments = await db.Payments
            .AsNoTracking()
            .Where(payment => payment.Status == PaymentStatus.Completed
                && payment.CompletedAtUtc != null
                && payment.CompletedAtUtc >= fromUtcInclusive
                && payment.CompletedAtUtc < toUtcExclusive)
            .Select(payment => new
            {
                CompletedAtUtc = payment.CompletedAtUtc!.Value,
                payment.Currency,
                payment.AmountMinorUnits
            })
            .ToListAsync(ct);

        return payments
            .GroupBy(payment => new
            {
                PeriodDate = DateOnly.FromDateTime(payment.CompletedAtUtc),
                payment.Currency
            })
            .OrderBy(group => group.Key.PeriodDate)
            .ThenBy(group => group.Key.Currency, StringComparer.Ordinal)
            .Select(group => new RevenueRow(
                group.Key.PeriodDate,
                group.Key.Currency,
                group.Count(),
                group.Sum(payment => payment.AmountMinorUnits)))
            .ToList();
    }

    public async Task<IReadOnlyList<UserGrowthRow>> GetUserGrowthAsync(
        DateTime fromUtcInclusive,
        DateTime toUtcExclusive,
        CancellationToken ct)
    {
        var patients = await AggregateRegistrationsAsync(
            db.Patients.AsNoTracking()
                .Where(entity => entity.CreatedAtUtc >= fromUtcInclusive && entity.CreatedAtUtc < toUtcExclusive)
                .Select(entity => entity.CreatedAtUtc),
            "patient",
            ct);

        var doctors = await AggregateRegistrationsAsync(
            db.Doctors.AsNoTracking()
                .Where(entity => entity.CreatedAtUtc >= fromUtcInclusive && entity.CreatedAtUtc < toUtcExclusive)
                .Select(entity => entity.CreatedAtUtc),
            "doctor",
            ct);

        var pharmacies = await AggregateRegistrationsAsync(
            db.Pharmacies.AsNoTracking()
                .Where(entity => entity.CreatedAtUtc >= fromUtcInclusive && entity.CreatedAtUtc < toUtcExclusive)
                .Select(entity => entity.CreatedAtUtc),
            "pharmacy",
            ct);

        var labPartners = await AggregateRegistrationsAsync(
            db.LabPartners.AsNoTracking()
                .Where(entity => entity.CreatedAtUtc >= fromUtcInclusive && entity.CreatedAtUtc < toUtcExclusive)
                .Select(entity => entity.CreatedAtUtc),
            "lab_partner",
            ct);

        return patients
            .Concat(doctors)
            .Concat(pharmacies)
            .Concat(labPartners)
            .OrderBy(row => row.PeriodDate)
            .ThenBy(row => row.EntityType, StringComparer.Ordinal)
            .ToList();
    }

    public async Task<IReadOnlyList<GeographicDistributionRow>> GetGeographicDistributionAsync(
        DateTime fromUtcInclusive,
        DateTime toUtcExclusive,
        CancellationToken ct)
    {
        var doctorConsultationCounts = await db.Appointments
            .AsNoTracking()
            .Where(appointment => appointment.Status == AppointmentStatus.Completed
                && appointment.CompletedAtUtc != null
                && appointment.CompletedAtUtc >= fromUtcInclusive
                && appointment.CompletedAtUtc < toUtcExclusive)
            .GroupBy(appointment => appointment.DoctorId)
            .Select(group => new { DoctorId = group.Key, Count = group.Count() })
            .ToDictionaryAsync(row => row.DoctorId, row => row.Count, ct);

        var doctors = await db.Doctors.AsNoTracking()
            .Where(doctor => doctor.ClinicLocation != null)
            .ToListAsync(ct);

        var pharmacies = await db.Pharmacies.AsNoTracking()
            .Where(pharmacy => pharmacy.Location != null)
            .ToListAsync(ct);

        var labPartners = await db.LabPartners.AsNoTracking()
            .Where(labPartner => labPartner.Location != null)
            .ToListAsync(ct);

        var doctorRows = doctors.Select(doctor => new GeographicDistributionRow(
            "doctor",
            doctor.Id,
            doctor.FullName,
            doctor.ClinicAddress,
            doctor.ClinicLocation!.Latitude,
            doctor.ClinicLocation.Longitude,
            doctorConsultationCounts.GetValueOrDefault(doctor.Id)));

        var pharmacyRows = pharmacies.Select(pharmacy => new GeographicDistributionRow(
            "pharmacy",
            pharmacy.Id,
            pharmacy.Name,
            pharmacy.Address,
            pharmacy.Location!.Latitude,
            pharmacy.Location.Longitude,
            0));

        var labPartnerRows = labPartners.Select(labPartner => new GeographicDistributionRow(
            "lab_partner",
            labPartner.Id,
            labPartner.Name,
            labPartner.Address,
            labPartner.Location!.Latitude,
            labPartner.Location.Longitude,
            0));

        return doctorRows
            .Concat(pharmacyRows)
            .Concat(labPartnerRows)
            .OrderBy(row => row.EntityType, StringComparer.Ordinal)
            .ThenBy(row => row.Name, StringComparer.Ordinal)
            .ToList();
    }

    private static async Task<IReadOnlyList<UserGrowthRow>> AggregateRegistrationsAsync(
        IQueryable<DateTime> createdAtQuery,
        string entityType,
        CancellationToken ct)
    {
        var createdAtValues = await createdAtQuery.ToListAsync(ct);
        return createdAtValues
            .GroupBy(createdAt => DateOnly.FromDateTime(createdAt))
            .Select(group => new UserGrowthRow(group.Key, entityType, group.Count()))
            .ToList();
    }
}
