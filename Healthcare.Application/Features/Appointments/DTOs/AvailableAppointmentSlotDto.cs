namespace Healthcare.Application.Features.Appointments.DTOs;

public class AvailableAppointmentSlotDto
{
    public DateTime StartDateTime { get; set; }

    public DateTime EndDateTime { get; set; }

    public string DisplayTime { get; set; } = string.Empty;

    public int DurationMinutes { get; set; }
}
