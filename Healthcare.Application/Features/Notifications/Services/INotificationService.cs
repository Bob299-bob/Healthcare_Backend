
using Healthcare.Application.DTOs.Common;
using Healthcare.Application.Features.Notifications.DTOs;

namespace Healthcare.Application.Features.Notifications.Services;

public interface INotificationService
{
    Task<IEnumerable<NotificationResponseDto>> GetMyNotificationsAsync(
        int userId);

    Task<IEnumerable<NotificationResponseDto>> GetUnreadNotificationsAsync(
        int userId);

    Task<PagedResponseDto<NotificationResponseDto>> GetPagedAsync(
        int userId,
        int pageNumber,
        int pageSize);

    Task MarkAsReadAsync(int notificationId, int userId);

    Task CreateNotificationAsync(
        int userId,
        int? appointmentId,
        string title,
        string message,
        string notificationType);
}
