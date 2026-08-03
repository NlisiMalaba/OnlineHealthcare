using HealthPlatform.Application.Notifications.Realtime;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace HealthPlatform.API.Hubs;

[Authorize]
public sealed class NotificationsHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        var userIdValue = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (Guid.TryParse(userIdValue, out var userId))
        {
            await Groups.AddToGroupAsync(
                Context.ConnectionId,
                NotificationGroupNames.ForUser(userId));
        }

        await base.OnConnectedAsync();
    }
}
