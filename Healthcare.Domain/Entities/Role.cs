namespace Healthcare.Domain.Entities;

public class Role
{
    public int RoleId { get; set; }

    public string RoleName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }


    // Navigation Property
    public ICollection<User> Users { get; set; } = new List<User>();
}