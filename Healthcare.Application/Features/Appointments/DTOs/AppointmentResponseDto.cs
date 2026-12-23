namespace Healthcare.Application.Features.Appointments.DTOs;

public class AppointmentResponseDto
{
    public int AppointmentId { get; set; }

    public int PatientId { get; set; }

    public int ProviderId { get; set; }

    public string PatientName { get; set; } = string.Empty;

    public string ProviderName { get; set; } = string.Empty;

    public DateTime AppointmentDateTime { get; set; }

    public DateTime AppointmentEndDateTime { get; set; }

    public string AppointmentType { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string ReasonForVisit { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}