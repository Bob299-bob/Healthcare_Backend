
using System.ComponentModel.DataAnnotations;

namespace Healthcare.Application.Features.Appointments.DTOs;

public class RescheduleAppointmentRequestDto
{
    [CustomValidation(
        typeof(RescheduleAppointmentRequestDto),
        nameof(ValidateNewAppointmentDateTime))]
    public DateTime NewAppointmentDateTime { get; set; }

    [StringLength(
        500,
        ErrorMessage = "Reason cannot exceed 500 characters.")]
    public string? Reason { get; set; }

    public static ValidationResult? ValidateNewAppointmentDateTime(
        DateTime appointmentDateTime,
        ValidationContext context)
    {
        if (appointmentDateTime == default)
        {
            return new ValidationResult(
                "New appointment date and time are required.");
        }

        return ValidationResult.Success;
    }
}
