namespace Healthcare.Domain.Entities;

public class ClinicalStaff
{
    public int StaffId { get; set; }

    public int UserId { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string? Department { get; set; }

    public string? Phone { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    public DateTime? ModifiedAt { get; set; }


    // Navigation Property

    public User User { get; set; } = null!;
}