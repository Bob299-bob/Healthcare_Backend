
using System.ComponentModel.DataAnnotations;

namespace Healthcare.Application.Features.Auth.DTOs;

public class LoginRequestDto
{
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [StringLength(72, MinimumLength = 1,
        ErrorMessage = "Password cannot exceed 72 characters.")]
    public string Password { get; set; } = string.Empty;
}
