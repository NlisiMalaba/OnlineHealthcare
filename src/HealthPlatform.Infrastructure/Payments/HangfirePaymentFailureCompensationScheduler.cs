using Hangfire;
using HealthPlatform.Application.Payments;
using HealthPlatform.Infrastructure.Jobs;

namespace HealthPlatform.Infrastructure.Payments;

public sealed class HangfirePaymentFailureCompensationScheduler : IPaymentFailureCompensationScheduler
{
    public void ScheduleCompensation(Guid paymentId, DateTime runAtUtc)
    {
        var delay = runAtUtc - DateTime.UtcNow;
        if (delay <= TimeSpan.Zero)
        {
            BackgroundJob.Enqueue<PaymentFailureCompensationJob>(job => job.Compensate(paymentId));
            return;
        }

        BackgroundJob.Schedule<PaymentFailureCompensationJob>(
            job => job.Compensate(paymentId),
            delay);
    }
}
