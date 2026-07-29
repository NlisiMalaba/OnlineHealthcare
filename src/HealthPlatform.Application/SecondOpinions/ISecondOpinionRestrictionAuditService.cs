namespace HealthPlatform.Application.SecondOpinions;

public interface ISecondOpinionRestrictionAuditService
{
    Task LogViolationAttemptAsync(
        Guid doctorId,
        Guid patientId,
        Guid secondOpinionId,
        string operation,
        CancellationToken ct);
}
