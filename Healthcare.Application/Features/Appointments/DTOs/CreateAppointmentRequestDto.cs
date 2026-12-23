
using System.ComponentModel.DataAnnotations;

namespace Healthcare.Application.Features.Appointments.DTOs;

public class CreateAppointmentRequestDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid provider.")]
    public int ProviderId { get; set; }

    [CustomValidation(
        typeof(CreateAppointmentRequestDto),
        nameof(ValidateAppointmentDateTime))]
    public DateTime AppointmentDateTime { get; set; }

    [Range(1, 240, ErrorMessage = "Duration must be between 1 and 240 minutes.")]
    public short DurationMinutes { get; set; } = 30;

    [Required(ErrorMessage = "Appointment type is required.")]
    [RegularExpression(
        "^(Regular|Emergency)$",
        ErrorMessage = "Appointment type must be Regular or Emergency.")]
    public string AppointmentType { get; set; } = "Regular";

    [Required(ErrorMessage = "Reason for visit is required.")]
    [StringLength(
        500,
        MinimumLength = 5,
        ErrorMessage = "Reason must be between 5 and 500 characters.")]
    public string ReasonForVisit { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid patient.")]
    public int? PatientId { get; set; }

    public static ValidationResult? ValidateAppointmentDateTime(
        DateTime appointmentDateTime,
        ValidationContext context)
    {
        if (appointmentDateTime == default)
        {
            return new ValidationResult(
                "Appointment date and time are required.");
        }

        return ValidationResult.Success;
    }
}
