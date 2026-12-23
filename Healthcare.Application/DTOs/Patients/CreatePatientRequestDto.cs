
using System.ComponentModel.DataAnnotations;

namespace Healthcare.Application.DTOs.Patients;

public class CreatePatientRequestDto
{
    [Range(1, int.MaxValue,
        ErrorMessage = "Please provide a valid user ID.")]
    public int UserId { get; set; }

    [Required(ErrorMessage = "First name is required.")]
    [StringLength(75, MinimumLength = 2,
        ErrorMessage = "First name must be between 2 and 75 characters.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required.")]
    [StringLength(75, MinimumLength = 2,
        ErrorMessage = "Last name must be between 2 and 75 characters.")]
    public string LastName { get; set; } = string.Empty;

    [CustomValidation(
        typeof(CreatePatientRequestDto),
        nameof(ValidateDateOfBirth))]
    public DateTime DateOfBirth { get; set; }

    [Required(ErrorMessage = "Gender is required.")]
    [RegularExpression(
        "^(Male|Female|Other)$",
        ErrorMessage = "Gender must be Male, Female or Other.")]
    public string Gender { get; set; } = string.Empty;

    [RegularExpression(
        "^(A\\+|A-|B\\+|B-|AB\\+|AB-|O\\+|O-)$",
        ErrorMessage = "Please provide a valid blood group.")]
    public string? BloodGroup { get; set; }

    [Phone(ErrorMessage = "Please enter a valid phone number.")]
    [StringLength(20, ErrorMessage = "Phone cannot exceed 20 characters.")]
    public string? Phone { get; set; }

    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters.")]
    public string? Email { get; set; }

    [StringLength(500, ErrorMessage = "Address cannot exceed 500 characters.")]
    public string? Address { get; set; }

    public static ValidationResult? ValidateDateOfBirth(
        DateTime dateOfBirth,
        ValidationContext context)
    {
        if (dateOfBirth == default)
        {
            return new ValidationResult(
                "Date of birth is required.");
        }

        if (dateOfBirth.Date > DateTime.UtcNow.Date)
        {
            return new ValidationResult(
                "Date of birth cannot be in the future.");
        }

        return ValidationResult.Success;
    }
}
