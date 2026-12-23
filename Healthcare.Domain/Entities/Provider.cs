namespace Healthcare.Domain.Entities;

public class Provider
{
    public int ProviderId { get; set; }

    public int UserId { get; set; }

    public int SpecializationId { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string LicenseNumber { get; set; } = string.Empty;

    public string? Phone { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    public DateTime? ModifiedAt { get; set; }


    // Navigation Properties

    public User User { get; set; } = null!;

    public Specialization Specialization { get; set; } = null!;

    public ICollection<ProviderAvailability> Availabilities { get; set; }
        = new List<ProviderAvailability>();

    public ICollection<ProviderTimeOff> TimeOffs { get; set; }
        = new List<ProviderTimeOff>();

    public ICollection<Appointment> Appointments { get; set; }
        = new List<Appointment>();

    public ICollection<Encounter> Encounters { get; set; }
        = new List<Encounter>();
}