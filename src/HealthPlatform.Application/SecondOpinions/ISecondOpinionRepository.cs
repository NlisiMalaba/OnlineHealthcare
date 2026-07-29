using HealthPlatform.Domain.SecondOpinions;

namespace HealthPlatform.Application.SecondOpinions;

public interface ISecondOpinionRepository
{
    Task AddAsync(SecondOpinion secondOpinion, CancellationToken ct);

    Task<SecondOpinion?> GetByIdAsync(Guid secondOpinionId, CancellationToken ct);

    Task<SecondOpinion?> GetPendingByPatientAndDoctorAsync(
        Guid patientId,
        Guid consultingDoctorId,
        CancellationToken ct);

    Task<SecondOpinion?> GetActiveGrantAsync(
        Guid patientId,
        Guid consultingDoctorId,
        CancellationToken ct);

    Task UpdateAsync(SecondOpinion secondOpinion, CancellationToken ct);
}
