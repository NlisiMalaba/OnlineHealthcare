using HealthPlatform.Application.Exceptions;
using HealthPlatform.Domain.Audit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HealthPlatform.Infrastructure.Persistence.Interceptors;

/// <summary>
/// Application-layer guard that rejects UPDATE/DELETE of <see cref="AuditLog"/> entities
/// before they reach PostgreSQL (covers InMemory tests and non-Postgres providers).
/// </summary>
public sealed class AuditLogImmutabilityInterceptor : SaveChangesInterceptor
{
    public const string ErrorCode = "AUDIT_LOG_IMMUTABLE";

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        RejectMutations(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        RejectMutations(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private static void RejectMutations(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        var hasMutation = context.ChangeTracker
            .Entries<AuditLog>()
            .Any(entry => entry.State is EntityState.Modified or EntityState.Deleted);

        if (hasMutation)
        {
            throw new DomainException(
                ErrorCode,
                "Audit logs are append-only and cannot be updated or deleted.");
        }
    }
}
