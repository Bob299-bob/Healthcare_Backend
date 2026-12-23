
namespace Healthcare.Application.Features.Providers.DTOs;

public class ProviderTimeOffResponseDto
{
    public int ProviderTimeOffId { get; set; }

    public int ProviderId { get; set; }

    public DateTime StartDateTime { get; set; }

    public DateTime EndDateTime { get; set; }

    public string? Reason { get; set; }

    public bool IsApproved { get; set; }
}
