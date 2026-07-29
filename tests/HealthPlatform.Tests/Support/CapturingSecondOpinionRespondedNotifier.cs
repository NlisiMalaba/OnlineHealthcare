using HealthPlatform.Application.SecondOpinions;

namespace HealthPlatform.Tests.Support;

public sealed class CapturingSecondOpinionRespondedNotifier : ISecondOpinionRespondedNotifier
{
    public List<Call> Calls { get; } = [];

    public Task NotifySecondOpinionRespondedAsync(
        Guid patientUserId,
        Guid consultingDoctorUserId,
        Guid secondOpinionId,
        string status,
        string? clinicalNotes,
        string? declineReason,
        CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        Calls.Add(new Call(
            patientUserId,
            consultingDoctorUserId,
            secondOpinionId,
            status,
            clinicalNotes,
            declineReason));
        return Task.CompletedTask;
    }

    public sealed record Call(
        Guid PatientUserId,
        Guid ConsultingDoctorUserId,
        Guid SecondOpinionId,
        string Status,
        string? ClinicalNotes,
        string? DeclineReason);
}
