using HealthPlatform.Application.SecondOpinions;
using Microsoft.Extensions.Logging;

namespace HealthPlatform.Infrastructure.SecondOpinions;

public sealed class LoggingSecondOpinionRespondedNotifier(
    ILogger<LoggingSecondOpinionRespondedNotifier> logger)
    : ISecondOpinionRespondedNotifier
{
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
        logger.LogInformation(
            "Second opinion responded notification for second opinion {SecondOpinionId}, status {Status}, patient user {PatientUserId}, consulting doctor user {ConsultingDoctorUserId}.",
            secondOpinionId,
            status,
            patientUserId,
            consultingDoctorUserId);
        return Task.CompletedTask;
    }
}
