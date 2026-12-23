using Healthcare.Application.DTOs.Common;
using Healthcare.Application.Features.Providers.DTOs;

namespace Healthcare.Application.Features.Providers.Services;

public interface IProviderService
{
    Task<IEnumerable<ProviderResponseDto>> GetAllAsync();

    Task<PagedResponseDto<ProviderResponseDto>> GetPagedAsync(
        int pageNumber,
        int pageSize);

    Task<ProviderResponseDto?> GetByIdAsync(int providerId);

    Task<ProviderResponseDto?> GetByUserIdAsync(int userId);

    Task<ProviderResponseDto> CreateAccountAsync(
        CreateProviderAccountRequestDto request);
}