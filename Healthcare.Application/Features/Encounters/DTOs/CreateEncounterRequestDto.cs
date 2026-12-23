
using System.ComponentModel.DataAnnotations;

namespace Healthcare.Application.Features.Encounters.DTOs;

public class CreateEncounterRequestDto
{
    [Range(1, int.MaxValue,
        ErrorMessage = "Please provide a valid appointment ID.")]
    public int AppointmentId { get; set; }

    [Required(ErrorMessage = "Symptoms are required.")]
    [StringLength(2000, MinimumLength = 2,
        ErrorMessage = "Symptoms must be between 2 and 2000 characters.")]
    public string Symptoms { get; set; } = string.Empty;

    [Required(ErrorMessage = "Diagnosis is required.")]
    [StringLength(2000, MinimumLength = 2,
        ErrorMessage = "Diagnosis must be between 2 and 2000 characters.")]
    public string Diagnosis { get; set; } = string.Empty;

    [Required(ErrorMessage = "Clinical notes are required.")]
    [StringLength(5000, MinimumLength = 2,
        ErrorMessage = "Clinical notes must be between 2 and 5000 characters.")]
    public string ClinicalNotes { get; set; } = string.Empty;

    [Required(ErrorMessage = "Treatment plan is required.")]
    [StringLength(2000, MinimumLength = 2,
        ErrorMessage = "Treatment plan must be between 2 and 2000 characters.")]
    public string TreatmentPlan { get; set; } = string.Empty;

    [CustomValidation(
        typeof(CreateEncounterRequestDto),
        nameof(ValidateFollowUpDate))]
    public DateTime? FollowUpDate { get; set; }

    public static ValidationResult? ValidateFollowUpDate(
        DateTime? followUpDate,
        ValidationContext context)
    {
        if (followUpDate.HasValue &&
            followUpDate.Value == default)
        {
            return new ValidationResult(
                "Please provide a valid follow-up date.");
        }

        return ValidationResult.Success;
    }
}
