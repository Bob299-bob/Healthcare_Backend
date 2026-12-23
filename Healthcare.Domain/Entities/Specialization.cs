namespace Healthcare.Domain.Entities;

public class Specialization
{
    public int SpecializationId { get; set; }

    public string SpecializationName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }


    // Navigation Property

    public ICollection<Provider> Providers { get; set; }
        = new List<Provider>();
}