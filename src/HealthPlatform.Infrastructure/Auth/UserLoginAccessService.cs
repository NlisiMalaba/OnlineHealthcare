using HealthPlatform.Application.Auth;
using HealthPlatform.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace HealthPlatform.Infrastructure.Auth;

public sealed class UserLoginAccessService(UserManager<ApplicationUser> userManager) : IUserLoginAccessService
{
    private static readonly DateTimeOffset PermanentRestrictionEnd = DateTimeOffset.MaxValue;

    public async Task RestrictLoginAsync(Guid userId, CancellationToken ct)
    {
        var user = await userManager.FindByIdAsync(userId.ToString())
            ?? throw new InvalidOperationException($"User '{userId}' was not found.");

        await userManager.SetLockoutEnabledAsync(user, true);
        await userManager.SetLockoutEndDateAsync(user, PermanentRestrictionEnd);
    }

    public async Task RestoreLoginAsync(Guid userId, CancellationToken ct)
    {
        var user = await userManager.FindByIdAsync(userId.ToString())
            ?? throw new InvalidOperationException($"User '{userId}' was not found.");

        await userManager.SetLockoutEndDateAsync(user, null);
        await userManager.ResetAccessFailedCountAsync(user);
    }
}
