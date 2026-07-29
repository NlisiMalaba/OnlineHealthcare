namespace HealthPlatform.Application.SecondOpinions;

public interface ISecondOpinionRequestedNotifier
{
    Task NotifySecondOpinionRequestedAsync(
        Guid patientUserId,
        Guid consultingDoctorUserId,
        Guid secondOpinionId,
        IReadOnlyList<string> sharedSections,
        CancellationToken ct);
}
