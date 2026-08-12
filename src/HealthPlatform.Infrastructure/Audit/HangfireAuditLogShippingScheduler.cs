using Hangfire;
using HealthPlatform.Application.Audit;
using HealthPlatform.Infrastructure.Jobs;

namespace HealthPlatform.Infrastructure.Audit;

public sealed class HangfireAuditLogShippingScheduler : IAuditLogShippingScheduler
{
    public void EnqueueShip(Guid auditLogId) =>
        BackgroundJob.Enqueue<AuditLogShippingJob>(job => job.Ship(auditLogId));
}
