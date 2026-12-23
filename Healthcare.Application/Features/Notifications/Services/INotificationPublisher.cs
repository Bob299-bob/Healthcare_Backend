
using Healthcare.Application.Features.Notifications.DTOs;

namespace Healthcare.Application.Features.Notifications.Services;

public interface INotificationPublisher
{
    Task PublishAsync(
        int userId,
        NotificationResponseDto notification);
}
