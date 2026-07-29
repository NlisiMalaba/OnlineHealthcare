using HealthPlatform.Application.SecondOpinions;
using HealthPlatform.Domain.SecondOpinions;
using Microsoft.EntityFrameworkCore;

namespace HealthPlatform.Infrastructure.Persistence.Repositories;

public sealed class SecondOpinionRepository(ApplicationDbContext db) : ISecondOpinionRepository
{
    public async Task AddAsync(SecondOpinion secondOpinion, CancellationToken ct)
    {
        await db.SecondOpinions.AddAsync(secondOpinion, ct);
        await db.SaveChangesAsync(ct);
    }

    public Task<SecondOpinion?> GetByIdAsync(Guid secondOpinionId, CancellationToken ct) =>
        db.SecondOpinions.SingleOrDefaultAsync(x => x.Id == secondOpinionId, ct);

    public Task<SecondOpinion?> GetPendingByPatientAndDoctorAsync(
        Guid patientId,
        Guid consultingDoctorId,
        CancellationToken ct) =>
        db.SecondOpinions.SingleOrDefaultAsync(
            x => x.PatientId == patientId
                && x.ConsultingDoctorId == consultingDoctorId
                && x.Status == SecondOpinionStatus.Pending,
            ct);

    public Task<SecondOpinion?> GetActiveGrantAsync(
        Guid patientId,
        Guid consultingDoctorId,
        CancellationToken ct) =>
        db.SecondOpinions.SingleOrDefaultAsync(
            x => x.PatientId == patientId
                && x.ConsultingDoctorId == consultingDoctorId
                && x.AccessGrantedAtUtc != null
                && x.AccessRevokedAtUtc == null,
            ct);

    public Task UpdateAsync(SecondOpinion secondOpinion, CancellationToken ct) =>
        db.SaveChangesAsync(ct);
}
