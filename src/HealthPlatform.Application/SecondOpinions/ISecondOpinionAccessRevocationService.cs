using HealthPlatform.Domain.SecondOpinions;

namespace HealthPlatform.Application.SecondOpinions;

public interface ISecondOpinionAccessRevocationService
{
    Task RevokeAccessAsync(SecondOpinion secondOpinion, DateTime revokedAtUtc, CancellationToken ct);
}
