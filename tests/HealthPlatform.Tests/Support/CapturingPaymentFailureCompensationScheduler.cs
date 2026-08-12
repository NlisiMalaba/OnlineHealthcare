using HealthPlatform.Application.Payments;

namespace HealthPlatform.Tests.Support;

public sealed class CapturingPaymentFailureCompensationScheduler : IPaymentFailureCompensationScheduler
{
    public List<(Guid PaymentId, DateTime RunAtUtc)> Scheduled { get; } = [];

    public void ScheduleCompensation(Guid paymentId, DateTime runAtUtc) =>
        Scheduled.Add((paymentId, runAtUtc));
}
