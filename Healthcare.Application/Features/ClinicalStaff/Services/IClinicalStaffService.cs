using Healthcare.Application.DTOs.Common;
using Healthcare.Application.Features.ClinicalStaff.DTOs;

namespace Healthcare.Application.Features.ClinicalStaff.Services;

public interface IClinicalStaffService
{
    Task<IEnumerable<ClinicalStaffResponseDto>> GetAllAsync();

    Task<PagedResponseDto<ClinicalStaffResponseDto>> GetPagedAsync(
        int pageNumber,
        int pageSize);

    Task<ClinicalStaffResponseDto?> GetByIdAsync(int staffId);

    Task<ClinicalStaffResponseDto?> GetByUserIdAsync(int userId);

    Task<ClinicalStaffResponseDto> CreateAccountAsync(
        CreateClinicalStaffAccountRequestDto request);
}