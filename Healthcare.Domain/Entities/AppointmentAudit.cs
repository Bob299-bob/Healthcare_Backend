namespace Healthcare.Domain.Entities;

public class AppointmentAudit
{
    public int AuditId { get; set; }

    public int AppointmentId { get; set; }

    public string Action { get; set; } = string.Empty;

    public DateTime? OldAppointmentDateTime { get; set; }

    public DateTime? NewAppointmentDateTime { get; set; }

    public string? OldStatus { get; set; }

    public string? NewStatus { get; set; }

    public int ChangedBy { get; set; }

    public string? ChangeReason { get; set; }

    public DateTime ChangedAt { get; set; }


    // Navigation Properties

    public Appointment Appointment { get; set; } = null!;

    public User ChangedByUser { get; set; } = null!;
}