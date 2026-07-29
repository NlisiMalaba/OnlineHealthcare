namespace HealthPlatform.Application.SecondOpinions;

public interface ISecondOpinionRespondedNotifier
{
    Task NotifySecondOpinionRespondedAsync(
        Guid patientUserId,
        Guid consultingDoctorUserId,
        Guid secondOpinionId,
        string status,
        string? clinicalNotes,
        string? declineReason,
        CancellationToken ct);
}
