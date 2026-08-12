namespace HealthPlatform.Application.Payments;

/// <summary>
/// Schedules outbox-driven compensating work after payment failure retention expires
/// (slot release + expire pending appointment/order).
/// </summary>
public interface IPaymentFailureCompensationScheduler
{
    void ScheduleCompensation(Guid paymentId, DateTime runAtUtc);
}
