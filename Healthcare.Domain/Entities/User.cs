namespace Healthcare.Domain.Entities;

public class User
{
    public int UserId { get; set; }

    public int RoleId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string? Phone { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    public DateTime? ModifiedAt { get; set; }


    // Navigation Properties

    public Role Role { get; set; } = null!;

    public Patient? Patient { get; set; }

    public Provider? Provider { get; set; }

    public ClinicalStaff? ClinicalStaff { get; set; }
}