
namespace Healthcare.Application.Features.Providers.DTOs;

public class ProviderAvailabilityResponseDto
{
    public int ProviderAvailabilityId { get; set; }

    public int ProviderId { get; set; }

    public byte DayOfWeek { get; set; }

    public string DayName { get; set; } = string.Empty;

    public TimeSpan StartTime { get; set; }

    public TimeSpan EndTime { get; set; }

    public short SlotDurationMinutes { get; set; }

    public bool IsActive { get; set; }
}
