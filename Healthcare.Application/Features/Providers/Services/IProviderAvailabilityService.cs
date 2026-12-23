
using Healthcare.Application.Features.Providers.DTOs;

namespace Healthcare.Application.Features.Providers.Services;

public interface IProviderAvailabilityService
{
    // Weekly availability
    Task<IEnumerable<ProviderAvailabilityResponseDto>>
        GetAvailabilityAsync(int providerId);

    Task<ProviderAvailabilityResponseDto>
        CreateAvailabilityAsync(
            CreateProviderAvailabilityRequestDto request);

    Task UpdateAvailabilityAsync(
        int availabilityId,
        CreateProviderAvailabilityRequestDto request);

    // Provider time off
    Task<IEnumerable<ProviderTimeOffResponseDto>>
        GetTimeOffAsync(int providerId);

    Task<ProviderTimeOffResponseDto>
        CreateTimeOffAsync(
            int providerId,
            CreateProviderTimeOffRequestDto request);

    // Admin approval/rejection
    Task ReviewTimeOffAsync(
        int timeOffId,
        bool isApproved);
}
