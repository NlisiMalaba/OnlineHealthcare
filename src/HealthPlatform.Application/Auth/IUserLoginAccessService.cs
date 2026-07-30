namespace HealthPlatform.Application.Auth;

/// <summary>
/// Admin-driven login access control (distinct from temporary failed-login lockout).
/// </summary>
public interface IUserLoginAccessService
{
    Task RestrictLoginAsync(Guid userId, CancellationToken ct);

    Task RestoreLoginAsync(Guid userId, CancellationToken ct);
}
