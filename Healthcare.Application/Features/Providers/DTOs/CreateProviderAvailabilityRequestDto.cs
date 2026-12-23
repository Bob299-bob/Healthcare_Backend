
using System.ComponentModel.DataAnnotations;

namespace Healthcare.Application.Features.Providers.DTOs;

public class CreateProviderAvailabilityRequestDto
{
    [Range(1, int.MaxValue,
        ErrorMessage = "Please provide a valid provider ID.")]
    public int ProviderId { get; set; }

    // Monday = 1, Tuesday = 2 ... Sunday = 7
    [Range(1, 7,
        ErrorMessage = "Day of week must be between 1 (Monday) and 7 (Sunday).")]
    public byte DayOfWeek { get; set; }

    [CustomValidation(
        typeof(CreateProviderAvailabilityRequestDto),
        nameof(ValidateStartTime))]
    public TimeSpan StartTime { get; set; }

    [CustomValidation(
        typeof(CreateProviderAvailabilityRequestDto),
        nameof(ValidateEndTime))]
    public TimeSpan EndTime { get; set; }

    [Range(1, 480,
        ErrorMessage = "Slot duration must be between 1 and 480 minutes.")]
    public short SlotDurationMinutes { get; set; } = 30;

    public static ValidationResult? ValidateStartTime(
        TimeSpan startTime,
        ValidationContext context)
    {
        if (startTime < TimeSpan.Zero ||
            startTime >= TimeSpan.FromDays(1))
        {
            return new ValidationResult(
                "Start time must be a valid time of day.");
        }

        return ValidationResult.Success;
    }

    public static ValidationResult? ValidateEndTime(
        TimeSpan endTime,
        ValidationContext context)
    {
        if (endTime <= TimeSpan.Zero ||
            endTime >= TimeSpan.FromDays(1))
        {
            return new ValidationResult(
                "End time must be a valid time of day.");
        }

        return ValidationResult.Success;
    }
}
