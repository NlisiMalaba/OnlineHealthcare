using HealthPlatform.Application.SecondOpinions;
using Microsoft.Extensions.Logging;

namespace HealthPlatform.Infrastructure.SecondOpinions;

public sealed class LoggingSecondOpinionRequestedNotifier(
    ILogger<LoggingSecondOpinionRequestedNotifier> logger)
    : ISecondOpinionRequestedNotifier
{
    public Task NotifySecondOpinionRequestedAsync(
        Guid patientUserId,
        Guid consultingDoctorUserId,
        Guid secondOpinionId,
        IReadOnlyList<string> sharedSections,
        CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        logger.LogInformation(
            "Second opinion requested notification for second opinion {SecondOpinionId}, patient user {PatientUserId}, consulting doctor user {ConsultingDoctorUserId}, sections {SectionCount}.",
            secondOpinionId,
            patientUserId,
            consultingDoctorUserId,
            sharedSections.Count);
        return Task.CompletedTask;
    }
}
