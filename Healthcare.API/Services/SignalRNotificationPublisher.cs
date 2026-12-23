
using Healthcare.API.Hubs;
using Healthcare.Application.Features.Notifications.DTOs;
using Healthcare.Application.Features.Notifications.Services;
using Microsoft.AspNetCore.SignalR;

namespace Healthcare.API.Services;

public class SignalRNotificationPublisher : INotificationPublisher
{
    private readonly IHubContext<NotificationsHub> _hubContext;

    public SignalRNotificationPublisher(
        IHubContext<NotificationsHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task PublishAsync(
        int userId,
        NotificationResponseDto notification)
    {
        await _hubContext.Clients
            .Group($"User_{userId}")
            .SendAsync("ReceiveNotification", notification);
    }
}
