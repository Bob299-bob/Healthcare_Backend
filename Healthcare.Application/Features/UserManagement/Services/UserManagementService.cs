
using Healthcare.Application.DTOs.Common;
using Healthcare.Application.Features.UserManagement.DTOs;
using Healthcare.Application.Features.UserManagement.Services;
using Healthcare.Application.Interfaces.Repositories;
using Healthcare.Domain.Entities;

namespace Healthcare.Application.Features.UserManagement.Services;

public class UserManagementService : IUserManagementService
{
    private readonly IUserManagementRepository _userRepository;

    public UserManagementService(
        IUserManagementRepository userRepository)
    {
        _userRepository = userRepository;
    }

    // GET ALL USERS
    public async Task<IEnumerable<UserManagementResponseDto>> GetAllUsersAsync()
    {
        var users = await _userRepository.GetAllUsersAsync();

        return users.Select(MapToResponse);
    }

    // GET USER BY ID
    public async Task<UserManagementResponseDto?> GetUserByIdAsync(
        int userId)
    {
        if (userId <= 0)
            throw new ArgumentException("Invalid user ID.");

        var user = await _userRepository.GetUserByIdAsync(userId);

        if (user == null)
            return null;

        return MapToResponse(user);
    }

    // GET PAGINATED USERS
    public async Task<PagedResponseDto<UserManagementResponseDto>> GetPagedAsync(
        int pageNumber,
        int pageSize)
    {
        if (pageNumber < 1)
            throw new ArgumentException(
                "Page number must be at least 1.");

        if (pageSize < 1 || pageSize > 100)
            throw new ArgumentException(
                "Page size must be between 1 and 100.");

        var result = await _userRepository.GetPagedAsync(
            pageNumber,
            pageSize);

        var totalPages = (int)Math.Ceiling(
            result.TotalCount / (double)pageSize);

        return new PagedResponseDto<UserManagementResponseDto>
        {
            Items = result.Items.Select(MapToResponse).ToList(),
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = result.TotalCount,
            TotalPages = totalPages
        };
    }

    // ACTIVATE OR DEACTIVATE USER
    public async Task<UserManagementResponseDto?> UpdateUserStatusAsync(
        int userId,
        int currentAdminId,
        bool isActive)
    {
        if (userId <= 0)
            throw new ArgumentException("Invalid user ID.");

        if (currentAdminId <= 0)
            throw new ArgumentException("Invalid admin ID.");

        var user = await _userRepository.GetUserByIdAsync(userId);

        if (user == null)
            return null;

        // Admin cannot deactivate their own account
        if (userId == currentAdminId && !isActive)
        {
            throw new InvalidOperationException(
                "You cannot deactivate your own account.");
        }

        // Prevent deactivation of the last active Admin
        if (user.Role.RoleName == "Admin" && !isActive && user.IsActive)
        {
            var allUsers = await _userRepository.GetAllUsersAsync();

            int activeAdminCount = allUsers.Count(u =>
                u.Role.RoleName == "Admin" && u.IsActive);

            if (activeAdminCount <= 1)
            {
                throw new InvalidOperationException(
                    "The last active Admin account cannot be deactivated.");
            }
        }

        user.IsActive = isActive;
        user.ModifiedAt = DateTime.UtcNow;

        await _userRepository.UpdateUserAsync(user);
        await _userRepository.SaveChangesAsync();

        return MapToResponse(user);
    }

    // MAP USER ENTITY TO RESPONSE DTO
    private static UserManagementResponseDto MapToResponse(User user)
    {
        return new UserManagementResponseDto
        {
            UserId = user.UserId,
            FullName = user.FullName,
            Email = user.Email,
            Phone = user.Phone,
            RoleName = user.Role.RoleName,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt
        };
    }
}
