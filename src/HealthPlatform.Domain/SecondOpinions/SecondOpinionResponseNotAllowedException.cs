namespace HealthPlatform.Domain.SecondOpinions;

public sealed class SecondOpinionResponseNotAllowedException(Guid secondOpinionId, SecondOpinionStatus status)
    : Exception($"Second opinion '{secondOpinionId}' cannot be responded to when status is '{status}'.")
{
    public Guid SecondOpinionId { get; } = secondOpinionId;

    public SecondOpinionStatus Status { get; } = status;
}
