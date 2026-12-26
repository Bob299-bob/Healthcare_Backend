
namespace Healthcare.Application.Features.UserManagement.DTOs;

public class UpdateUserRequestDto
{
    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? Phone { get; set; }
}
