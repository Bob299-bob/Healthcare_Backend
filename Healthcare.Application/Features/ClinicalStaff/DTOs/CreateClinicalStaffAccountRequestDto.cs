
using System.ComponentModel.DataAnnotations;

namespace Healthcare.Application.Features.ClinicalStaff.DTOs;

public class CreateClinicalStaffAccountRequestDto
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

    [Required(ErrorMessage = "Employee code is required.")]
    [StringLength(30, MinimumLength = 2,
        ErrorMessage = "Employee code must be between 2 and 30 characters.")]
    public string EmployeeCode { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Department cannot exceed 100 characters.")]
    public string? Department { get; set; }

    [Phone(ErrorMessage = "Please enter a valid phone number.")]
    [StringLength(20, ErrorMessage = "Phone cannot exceed 20 characters.")]
    public string? Phone { get; set; }
}
