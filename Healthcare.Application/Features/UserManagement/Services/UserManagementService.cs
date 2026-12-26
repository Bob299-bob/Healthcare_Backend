
using Healthcare.Application.DTOs.Common;
using Healthcare.Application.Features.UserManagement.DTOs;
using Healthcare.Application.Interfaces.Repositories;
using Healthcare.Domain.Entities;
using System.Net.Mail;

namespace Healthcare.Application.Features.UserManagement.Services;

public class UserManagementService : IUserManagementService
{
    private readonly IUserManagementRepository _userRepository;
    private readonly IUserRepository _identityUserRepository;

    public UserManagementService(
        IUserManagementRepository userRepository,
        IUserRepository identityUserRepository)
    {
        _userRepository = userRepository;
        _identityUserRepository = identityUserRepository;
    }

    // GET ALL USERS
    public async Task<IEnumerable<UserManagementResponseDto>> GetAllUsersAsync()
    {
        var users = await _userRepository.GetAllUsersAsync();

        return users.Select(MapToResponse);
    }

    // GET USER BY ID
    public async Task<UserManagementResponseDto?> GetUserByIdAsync(int userId)
    {
        if (userId <= 0)
            throw new ArgumentException("Invalid user ID.");

        var user = await _userRepository.GetUserByIdAsync(userId);

        return user == null ? null : MapToResponse(user);
    }

    // GET PAGINATED USERS
    public async Task<PagedResponseDto<UserManagementResponseDto>> GetPagedAsync(
        int pageNumber,
        int pageSize)
    {
        if (pageNumber < 1)
            throw new ArgumentException("Page number must be at least 1.");

        if (pageSize < 1 || pageSize > 100)
            throw new ArgumentException("Page size must be between 1 and 100.");

        var result = await _userRepository.GetPagedAsync(pageNumber, pageSize);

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

        if (userId == currentAdminId && !isActive)
        {
            throw new InvalidOperationException(
                "You cannot deactivate your own account.");
        }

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

    // UPDATE USER DETAILS
    public async Task<UserManagementResponseDto?> UpdateUserAsync(
        int userId,
        UpdateUserRequestDto request)
    {
        if (userId <= 0)
            throw new ArgumentException("Invalid user ID.");

        if (request == null)
            throw new ArgumentException("Update request is required.");

        if (string.IsNullOrWhiteSpace(request.FullName))
            throw new ArgumentException("Full name is required.");

        if (string.IsNullOrWhiteSpace(request.Email))
            throw new ArgumentException("Email is required.");

        var fullName = request.FullName.Trim();
        var email = request.Email.Trim().ToLowerInvariant();

        if (fullName.Length > 150)
            throw new ArgumentException("Full name cannot exceed 150 characters.");

        if (email.Length > 254)
            throw new ArgumentException("Email cannot exceed 254 characters.");

        try
        {
            var mailAddress = new MailAddress(email);

            if (!string.Equals(
                mailAddress.Address,
                email,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Please enter a valid email address.");
            }
        }
        catch (FormatException)
        {
            throw new ArgumentException("Please enter a valid email address.");
        }

        var user = await _userRepository.GetUserByIdAsync(userId);

        if (user == null)
            return null;

        // Check duplicate email only when email is changed.
        if (!string.Equals(
            user.Email,
            email,
            StringComparison.OrdinalIgnoreCase))
        {
            if (await _identityUserRepository.EmailExistsAsync(email))
            {
                throw new InvalidOperationException(
                    "Email address is already registered.");
            }
        }

        user.FullName = fullName;
        user.Email = email;
        user.Phone = string.IsNullOrWhiteSpace(request.Phone)
            ? null
            : request.Phone.Trim();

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
            Phone = user.Phone ?? string.Empty,
            RoleName = user.Role.RoleName,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt
        };
    }
}
