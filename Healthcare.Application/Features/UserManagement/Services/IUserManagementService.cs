
using Healthcare.Application.DTOs.Common;
using Healthcare.Application.Features.UserManagement.DTOs;

namespace Healthcare.Application.Features.UserManagement.Services;

public interface IUserManagementService
{
    Task<IEnumerable<UserManagementResponseDto>> GetAllUsersAsync();

    Task<UserManagementResponseDto?> GetUserByIdAsync(int userId);

    Task<PagedResponseDto<UserManagementResponseDto>> GetPagedAsync(
        int pageNumber,
        int pageSize);

    Task<UserManagementResponseDto?> UpdateUserStatusAsync(
        int userId,
        int currentAdminId,
        bool isActive);

    Task<UserManagementResponseDto?> UpdateUserAsync(
int userId,
UpdateUserRequestDto request);
}
