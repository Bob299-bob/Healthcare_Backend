
using System.ComponentModel.DataAnnotations;

namespace Healthcare.Application.Features.Providers.DTOs;

public class CreateProviderAccountRequestDto
{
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

    [Required(ErrorMessage = "First name is required.")]
    [StringLength(75, MinimumLength = 2,
        ErrorMessage = "First name must be between 2 and 75 characters.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required.")]
    [StringLength(75, MinimumLength = 2,
        ErrorMessage = "Last name must be between 2 and 75 characters.")]
    public string LastName { get; set; } = string.Empty;

    [Range(1, int.MaxValue,
        ErrorMessage = "Please select a valid specialization.")]
    public int SpecializationId { get; set; }

    [Required(ErrorMessage = "License number is required.")]
    [StringLength(50, MinimumLength = 3,
        ErrorMessage = "License number must be between 3 and 50 characters.")]
    public string LicenseNumber { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Please enter a valid phone number.")]
    [StringLength(20, ErrorMessage = "Phone cannot exceed 20 characters.")]
    public string? Phone { get; set; }
}
