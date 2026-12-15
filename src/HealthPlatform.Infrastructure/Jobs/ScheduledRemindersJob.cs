using HealthPlatform.Application.Appointments;
using Microsoft.Extensions.Logging;

namespace HealthPlatform.Infrastructure.Jobs;

/// <summary>
/// Hangfire recurring job for appointment reminders.
/// </summary>
public sealed class ScheduledRemindersJob(
    IAppointmentReminderDispatcher appointmentReminderDispatcher,
    ILogger<ScheduledRemindersJob> logger)
{
    public async Task RunAsync(CancellationToken ct = default)
    {
        var appointmentDispatched = await appointmentReminderDispatcher.DispatchDueRemindersAsync(ct);
        if (appointmentDispatched > 0)
        {
            logger.LogInformation(
                "Scheduled reminders dispatched {AppointmentCount} appointment reminder(s).",
                appointmentDispatched);
        }
        else
        {
            logger.LogDebug("Scheduled reminders tick — no appointment reminders due.");
        }
    }

    public void Run()
    {
        RunAsync(CancellationToken.None).GetAwaiter().GetResult();
    }
}
