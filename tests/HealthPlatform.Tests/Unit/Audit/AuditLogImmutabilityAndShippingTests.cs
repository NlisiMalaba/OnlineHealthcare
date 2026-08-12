using HealthPlatform.Application.Audit;
using HealthPlatform.Application.Exceptions;
using HealthPlatform.Domain.Audit;
using HealthPlatform.Infrastructure.Jobs;
using HealthPlatform.Infrastructure.Persistence.Interceptors;
using HealthPlatform.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Unit.Audit;

public sealed class AuditLogImmutabilityInterceptorTests
{
    [Fact]
    public async Task SaveChanges_rejects_update_of_audit_log()
    {
        await using var host = new PatientRegistrationTestHost();
        var repository = host.GetRequiredService<IAuditLogRepository>();
        var auditLog = CreateSampleAuditLog();
        await repository.AppendAsync(auditLog, CancellationToken.None);

        var tracked = await host.DbContext.AuditLogs.SingleAsync(log => log.Id == auditLog.Id);
        host.DbContext.Entry(tracked).Property(log => log.Action).CurrentValue = "tampered";

        var exception = await Assert.ThrowsAsync<DomainException>(
            () => host.DbContext.SaveChangesAsync());

        Assert.Equal(AuditLogImmutabilityInterceptor.ErrorCode, exception.Code);
    }

    [Fact]
    public async Task SaveChanges_rejects_delete_of_audit_log()
    {
        await using var host = new PatientRegistrationTestHost();
        var repository = host.GetRequiredService<IAuditLogRepository>();
        var auditLog = CreateSampleAuditLog();
        await repository.AppendAsync(auditLog, CancellationToken.None);

        var tracked = await host.DbContext.AuditLogs.SingleAsync(log => log.Id == auditLog.Id);
        host.DbContext.AuditLogs.Remove(tracked);

        var exception = await Assert.ThrowsAsync<DomainException>(
            () => host.DbContext.SaveChangesAsync());

        Assert.Equal(AuditLogImmutabilityInterceptor.ErrorCode, exception.Code);
    }

    private static AuditLog CreateSampleAuditLog() =>
        AuditLog.Create(
            Guid.CreateVersion7(),
            AuditActorType.Doctor,
            AuditActions.HealthRecordAccessed,
            "health_record",
            Guid.CreateVersion7(),
            DateTime.UtcNow,
            "127.0.0.1",
            "unit-test");
}

public sealed class AuditLogRepositoryShippingTests
{
    [Fact]
    public async Task AppendAsync_enqueues_central_store_shipping()
    {
        await using var host = new PatientRegistrationTestHost();
        var repository = host.GetRequiredService<IAuditLogRepository>();
        var scheduler = host.GetRequiredService<CapturingAuditLogShippingScheduler>();
        var auditLog = AuditLog.Create(
            Guid.CreateVersion7(),
            AuditActorType.Patient,
            AuditActions.HealthRecordAccessGranted,
            "health_record",
            Guid.CreateVersion7(),
            DateTime.UtcNow,
            null,
            null);

        await repository.AppendAsync(auditLog, CancellationToken.None);

        Assert.Contains(auditLog.Id, scheduler.EnqueuedIds);
    }
}

public sealed class AuditLogShippingJobTests
{
    [Fact]
    public async Task ShipAsync_loads_audit_log_and_ships_to_central_store()
    {
        await using var host = new PatientRegistrationTestHost();
        var repository = host.GetRequiredService<IAuditLogRepository>();
        var store = host.GetRequiredService<CapturingAuditLogCentralStore>();
        var auditLog = AuditLog.Create(
            Guid.CreateVersion7(),
            AuditActorType.Admin,
            AuditActions.HealthRecordAccessDenied,
            "health_record",
            Guid.CreateVersion7(),
            DateTime.UtcNow,
            null,
            null);
        await repository.AppendAsync(auditLog, CancellationToken.None);
        store.Shipped.Clear();

        var job = new AuditLogShippingJob(
            repository,
            store,
            Microsoft.Extensions.Logging.Abstractions.NullLogger<AuditLogShippingJob>.Instance);

        await job.ShipAsync(auditLog.Id, CancellationToken.None);

        Assert.Single(store.Shipped);
        Assert.Equal(auditLog.Id, store.Shipped[0].Id);
    }

    [Fact]
    public async Task RunAsync_ships_recent_audit_logs_idempotently()
    {
        await using var host = new PatientRegistrationTestHost();
        var repository = host.GetRequiredService<IAuditLogRepository>();
        var store = host.GetRequiredService<CapturingAuditLogCentralStore>();
        var first = AuditLog.Create(
            Guid.CreateVersion7(),
            AuditActorType.Doctor,
            AuditActions.HealthRecordAccessed,
            "health_record",
            Guid.CreateVersion7(),
            DateTime.UtcNow,
            null,
            null);
        var second = AuditLog.Create(
            Guid.CreateVersion7(),
            AuditActorType.Doctor,
            AuditActions.HealthRecordAccessDenied,
            "health_record",
            Guid.CreateVersion7(),
            DateTime.UtcNow,
            null,
            null);
        await repository.AppendAsync(first, CancellationToken.None);
        await repository.AppendAsync(second, CancellationToken.None);
        store.Shipped.Clear();

        var job = new AuditLogShippingJob(
            repository,
            store,
            Microsoft.Extensions.Logging.Abstractions.NullLogger<AuditLogShippingJob>.Instance);

        await job.RunAsync(CancellationToken.None);

        Assert.Equal(2, store.Shipped.Count);
        Assert.Contains(store.Shipped, log => log.Id == first.Id);
        Assert.Contains(store.Shipped, log => log.Id == second.Id);
    }
}
