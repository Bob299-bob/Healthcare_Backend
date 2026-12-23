namespace Healthcare.Domain.Entities;

public class ProviderAvailability
{
    public int ProviderAvailabilityId { get; set; }

    public int ProviderId { get; set; }

    public byte DayOfWeek { get; set; }

    public TimeSpan StartTime { get; set; }

    public TimeSpan EndTime { get; set; }

    public short SlotDurationMinutes { get; set; } = 30;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    public DateTime? ModifiedAt { get; set; }


    // Navigation Property

    public Provider Provider { get; set; } = null!;
}