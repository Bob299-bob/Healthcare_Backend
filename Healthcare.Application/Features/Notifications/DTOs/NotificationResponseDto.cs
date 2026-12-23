
namespace Healthcare.Application.Features.Notifications.DTOs;

public class NotificationResponseDto
{
    public int NotificationId { get; set; }
    public int UserId { get; set; }
    public int? AppointmentId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string NotificationType { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ReadAt { get; set; }
}
