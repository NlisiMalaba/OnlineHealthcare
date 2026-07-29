using HealthPlatform.Application.SecondOpinions;

namespace HealthPlatform.Tests.Support;

public sealed class CapturingSecondOpinionRequestedNotifier : ISecondOpinionRequestedNotifier
{
    public List<Call> Calls { get; } = [];

    public Task NotifySecondOpinionRequestedAsync(
        Guid patientUserId,
        Guid consultingDoctorUserId,
        Guid secondOpinionId,
        IReadOnlyList<string> sharedSections,
        CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        Calls.Add(new Call(
            patientUserId,
            consultingDoctorUserId,
            secondOpinionId,
            sharedSections));
        return Task.CompletedTask;
    }

    public sealed record Call(
        Guid PatientUserId,
        Guid ConsultingDoctorUserId,
        Guid SecondOpinionId,
        IReadOnlyList<string> SharedSections);
}
