namespace Healthcare.Domain.Entities;

public class ProviderTimeOff
{
    public int ProviderTimeOffId { get; set; }

    public int ProviderId { get; set; }

    public DateTime StartDateTime { get; set; }

    public DateTime EndDateTime { get; set; }

    public string? Reason { get; set; }

    public bool IsApproved { get; set; } = false;

    public DateTime CreatedAt { get; set; }

    public DateTime? ModifiedAt { get; set; }


    // Navigation Property

    public Provider Provider { get; set; } = null!;
}