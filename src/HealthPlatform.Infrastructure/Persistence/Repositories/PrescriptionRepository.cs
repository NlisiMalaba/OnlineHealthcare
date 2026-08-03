using HealthPlatform.Application.Prescriptions;
using HealthPlatform.Domain.Prescriptions;
using Microsoft.EntityFrameworkCore;

namespace HealthPlatform.Infrastructure.Persistence.Repositories;

public sealed class PrescriptionRepository(ApplicationDbContext db) : IPrescriptionRepository
{
    public async Task AddAsync(Prescription prescription, CancellationToken ct)
    {
        await db.Prescriptions.AddAsync(prescription, ct);
        await db.SaveChangesAsync(ct);
    }

    public Task<Prescription?> GetByIdAsync(Guid prescriptionId, CancellationToken ct) =>
        db.Prescriptions.SingleOrDefaultAsync(p => p.Id == prescriptionId, ct);

    public Task<Prescription?> GetByIdForPatientAsync(Guid prescriptionId, Guid patientId, CancellationToken ct) =>
        db.Prescriptions.SingleOrDefaultAsync(
            p => p.Id == prescriptionId && p.PatientId == patientId,
            ct);

    public Task<Prescription?> GetByIdForDoctorAsync(Guid prescriptionId, Guid doctorId, CancellationToken ct) =>
        db.Prescriptions.SingleOrDefaultAsync(
            p => p.Id == prescriptionId && p.DoctorId == doctorId,
            ct);

    public async Task<IReadOnlyList<Prescription>> ListByDoctorIdAsync(Guid doctorId, CancellationToken ct) =>
        await db.Prescriptions
            .AsNoTracking()
            .Where(p => p.DoctorId == doctorId)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Prescription>> ListActiveByPatientIdAsync(Guid patientId, CancellationToken ct) =>
        await db.Prescriptions
            .AsNoTracking()
            .Where(p => p.PatientId == patientId && p.Status == PrescriptionStatus.Active)
            .OrderByDescending(p => p.IssuedAtUtc)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Prescription>> ListByPatientIdAsync(Guid patientId, CancellationToken ct) =>
        await db.Prescriptions
            .AsNoTracking()
            .Where(p => p.PatientId == patientId)
            .OrderByDescending(p => p.IssuedAtUtc)
            .ToListAsync(ct);

    public Task UpdateAsync(Prescription prescription, CancellationToken ct) =>
        db.SaveChangesAsync(ct);
}
