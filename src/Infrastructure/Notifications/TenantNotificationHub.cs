using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Infrastructure.Notifications;

[Authorize]
public sealed class TenantNotificationHub : Hub
{
    public Task SubscribeTenant(string tenantId) => Groups.AddToGroupAsync(Context.ConnectionId, $"tenant:{tenantId}");
}
