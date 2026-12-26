namespace Healthcare.Application.Features.Providers.DTOs;

public class ProviderResponseDto
{
    public int ProviderId { get; set; }
    public int UserId { get; set; }

    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public int SpecializationId { get; set; }
    public string SpecializationName { get; set; } = string.Empty;

    public string LicenseNumber { get; set; } = string.Empty;
    public string? Phone { get; set; }

    public bool IsActive { get; set; }
    public bool IsAccountActive { get; set; }
}
