
using System.ComponentModel.DataAnnotations;

namespace Healthcare.Application.Features.Providers.DTOs;

public class CreateProviderTimeOffRequestDto
{
    [CustomValidation(
        typeof(CreateProviderTimeOffRequestDto),
        nameof(ValidateStartDateTime))]
    public DateTime StartDateTime { get; set; }

    [CustomValidation(
        typeof(CreateProviderTimeOffRequestDto),
        nameof(ValidateEndDateTime))]
    public DateTime EndDateTime { get; set; }

    [StringLength(500,
        ErrorMessage = "Reason cannot exceed 500 characters.")]
    public string? Reason { get; set; }

    public static ValidationResult? ValidateStartDateTime(
        DateTime startDateTime,
        ValidationContext context)
    {
        if (startDateTime == default)
        {
            return new ValidationResult(
                "Start date and time are required.");
        }

        return ValidationResult.Success;
    }

    public static ValidationResult? ValidateEndDateTime(
        DateTime endDateTime,
        ValidationContext context)
    {
        if (endDateTime == default)
        {
            return new ValidationResult(
                "End date and time are required.");
        }

        return ValidationResult.Success;
    }
}
