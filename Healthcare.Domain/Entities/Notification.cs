using Healthcare.Domain.Enums;

namespace Healthcare.Domain.Entities;

public class Notification
{
    public int NotificationId { get; set; }

    public int UserId { get; set; }

    public int? AppointmentId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public NotificationType NotificationType { get; set; }

    public bool IsRead { get; set; } = false;

    public DateTime CreatedAt { get; set; }

    public DateTime? ReadAt { get; set; }


    // Navigation Properties

    public User User { get; set; } = null!;

    public Appointment? Appointment { get; set; }
}