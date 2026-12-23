
using Healthcare.Application.DTOs.Common;
using Healthcare.Application.Features.Notifications.DTOs;
using Healthcare.Application.Interfaces.Repositories;
using Healthcare.Domain.Entities;
using Healthcare.Domain.Enums;

namespace Healthcare.Application.Features.Notifications.Services;

public class NotificationService : INotificationService
{
    private readonly INotificationRepository _notificationRepository;
    private readonly INotificationPublisher _notificationPublisher;

    public NotificationService(
        INotificationRepository notificationRepository,
        INotificationPublisher notificationPublisher)
    {
        _notificationRepository = notificationRepository;
        _notificationPublisher = notificationPublisher;
    }

    // GET MY NOTIFICATIONS
    public async Task<IEnumerable<NotificationResponseDto>>
        GetMyNotificationsAsync(int userId)
    {
        if (userId <= 0)
            throw new ArgumentException("Invalid user ID.");

        var notifications =
            await _notificationRepository.GetByUserIdAsync(userId);

        return notifications.Select(MapToResponse);
    }

    // GET UNREAD NOTIFICATIONS
    public async Task<IEnumerable<NotificationResponseDto>>
        GetUnreadNotificationsAsync(int userId)
    {
        if (userId <= 0)
            throw new ArgumentException("Invalid user ID.");

        var notifications =
            await _notificationRepository.GetUnreadByUserIdAsync(userId);

        return notifications.Select(MapToResponse);
    }

    // GET PAGINATED NOTIFICATIONS
    public async Task<PagedResponseDto<NotificationResponseDto>>
        GetPagedAsync(
            int userId,
            int pageNumber,
            int pageSize)
    {
        if (userId <= 0)
            throw new ArgumentException("Invalid user ID.");

        if (pageNumber < 1)
            throw new ArgumentException(
                "Page number must be at least 1.");

        if (pageSize < 1 || pageSize > 100)
            throw new ArgumentException(
                "Page size must be between 1 and 100.");

        var result = await _notificationRepository.GetPagedAsync(
            userId,
            pageNumber,
            pageSize);

        var totalPages = (int)Math.Ceiling(
            result.TotalCount / (double)pageSize);

        return new PagedResponseDto<NotificationResponseDto>
        {
            Items = result.Items.Select(MapToResponse).ToList(),
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = result.TotalCount,
            TotalPages = totalPages
        };
    }

    // MARK NOTIFICATION AS READ
    public async Task MarkAsReadAsync(int notificationId, int userId)
    {
        if (notificationId <= 0 || userId <= 0)
            throw new ArgumentException("Invalid notification or user ID.");

        var notification =
            await _notificationRepository.GetByIdAsync(notificationId);

        if (notification == null)
            throw new InvalidOperationException("Notification not found.");

        if (notification.UserId != userId)
            throw new UnauthorizedAccessException(
                "You cannot update another user's notification.");

        if (notification.IsRead)
            return;

        notification.IsRead = true;
        notification.ReadAt = DateTime.UtcNow;

        await _notificationRepository.UpdateAsync(notification);
        await _notificationRepository.SaveChangesAsync();
    }

    // CREATE NOTIFICATION
    public async Task CreateNotificationAsync(
        int userId,
        int? appointmentId,
        string title,
        string message,
        string notificationType)
    {
        if (userId <= 0)
            throw new ArgumentException("Invalid user ID.");

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Notification title is required.");

        if (string.IsNullOrWhiteSpace(message))
            throw new ArgumentException("Notification message is required.");

        if (!Enum.TryParse<NotificationType>(
            notificationType,
            true,
            out var parsedType))
        {
            throw new ArgumentException("Invalid notification type.");
        }

        var notification = new Notification
        {
            UserId = userId,
            AppointmentId = appointmentId,
            Title = title.Trim(),
            Message = message.Trim(),
            NotificationType = parsedType,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        // Save notification permanently first.
        await _notificationRepository.AddAsync(notification);
        await _notificationRepository.SaveChangesAsync();

        var response = MapToResponse(notification);

        // Attempt real-time delivery.
        // A SignalR failure must not undo the saved notification.
        try
        {
            await _notificationPublisher.PublishAsync(userId, response);
        }
        catch (Exception)
        {
            // The notification remains available through the API.
        }
    }

    // MAP ENTITY TO RESPONSE DTO
    private static NotificationResponseDto MapToResponse(
        Notification notification)
    {
        return new NotificationResponseDto
        {
            NotificationId = notification.NotificationId,
            UserId = notification.UserId,
            AppointmentId = notification.AppointmentId,
            Title = notification.Title,
            Message = notification.Message,
            NotificationType = notification.NotificationType.ToString(),
            IsRead = notification.IsRead,
            CreatedAt = notification.CreatedAt,
            ReadAt = notification.ReadAt
        };
    }
}
