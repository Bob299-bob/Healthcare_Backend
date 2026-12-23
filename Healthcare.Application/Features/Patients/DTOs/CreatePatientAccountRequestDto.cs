
using System.ComponentModel.DataAnnotations;

namespace Healthcare.Application.Features.Patients.DTOs;

public class CreatePatientAccountRequestDto
{
    // Login details

    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(150, MinimumLength = 2,
        ErrorMessage = "Full name must be between 2 and 150 characters.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [StringLength(72, MinimumLength = 8,
        ErrorMessage = "Password must be between 8 and 72 characters.")]
    public string Password { get; set; } = string.Empty;

    // Patient details

    [Required(ErrorMessage = "First name is required.")]
    [StringLength(75, MinimumLength = 2,
        ErrorMessage = "First name must be between 2 and 75 characters.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required.")]
    [StringLength(75, MinimumLength = 2,
        ErrorMessage = "Last name must be between 2 and 75 characters.")]
    public string LastName { get; set; } = string.Empty;

    [CustomValidation(
        typeof(CreatePatientAccountRequestDto),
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
