using Healthcare.Domain.Enums;

namespace Healthcare.Domain.Entities;

public class Appointment
{
    public int AppointmentId { get; set; }

    public int PatientId { get; set; }

    public int ProviderId { get; set; }

    public DateTime AppointmentDateTime { get; set; }

    public DateTime AppointmentEndDateTime { get; set; }

    public AppointmentType AppointmentType { get; set; }
        = AppointmentType.Regular;

    public BookingSource BookingSource { get; set; }

    public string? ReasonForVisit { get; set; }

    public AppointmentStatus Status { get; set; }
        = AppointmentStatus.Scheduled;

    public string? CancellationReason { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ModifiedAt { get; set; }


    // Navigation Properties

    public Patient Patient { get; set; } = null!;

    public Provider Provider { get; set; } = null!;

    public User CreatedByUser { get; set; } = null!;

    public Encounter? Encounter { get; set; }

    public ICollection<AppointmentAudit> AppointmentAudits { get; set; }
        = new List<AppointmentAudit>();

    public ICollection<Notification> Notifications { get; set; }
        = new List<Notification>();
}