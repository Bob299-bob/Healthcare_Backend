
using System.ComponentModel.DataAnnotations;

namespace Healthcare.Application.Features.Appointments.DTOs;

public class CancelAppointmentRequestDto
{
    [Required(ErrorMessage = "Cancellation reason is required.")]
    [StringLength(
        500,
        MinimumLength = 5,
        ErrorMessage = "Cancellation reason must be between 5 and 500 characters.")]
    public string CancellationReason { get; set; } = string.Empty;
}
