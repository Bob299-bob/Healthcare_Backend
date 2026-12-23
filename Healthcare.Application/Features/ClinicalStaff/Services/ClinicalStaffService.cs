using Healthcare.Application.DTOs.Common;
using Healthcare.Application.Features.ClinicalStaff.DTOs;
using Healthcare.Application.Interfaces;
using Healthcare.Application.Interfaces.Repositories;
using Healthcare.Domain.Entities;
using System.Text;

namespace Healthcare.Application.Features.ClinicalStaff.Services;

public class ClinicalStaffService : IClinicalStaffService
{
    private readonly IClinicalStaffRepository _staffRepository;
    private readonly IUserRepository _userRepository;
    private readonly IPasswordService _passwordService;

    public ClinicalStaffService(
        IClinicalStaffRepository staffRepository,
        IUserRepository userRepository,
        IPasswordService passwordService)
    {
        _staffRepository = staffRepository;
        _userRepository = userRepository;
        _passwordService = passwordService;
    }

    public async Task<IEnumerable<ClinicalStaffResponseDto>> GetAllAsync()
    {
        var staff = await _staffRepository.GetAllAsync();

        return staff.Select(MapToResponse);
    }

    public async Task<PagedResponseDto<ClinicalStaffResponseDto>> GetPagedAsync(
        int pageNumber,
        int pageSize)
    {
        if (pageNumber < 1)
        {
            throw new ArgumentException(
                "Page number must be at least 1.");
        }

        if (pageSize < 1 || pageSize > 100)
        {
            throw new ArgumentException(
                "Page size must be between 1 and 100.");
        }

        var result = await _staffRepository.GetPagedAsync(
            pageNumber,
            pageSize);

        var totalPages = (int)Math.Ceiling(
            result.TotalCount / (double)pageSize);

        return new PagedResponseDto<ClinicalStaffResponseDto>
        {
            Items = result.Items.Select(MapToResponse),
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = result.TotalCount,
            TotalPages = totalPages
        };
    }

    public async Task<ClinicalStaffResponseDto?> GetByIdAsync(int staffId)
    {
        var staff = await _staffRepository.GetByIdAsync(staffId);

        return staff == null ? null : MapToResponse(staff);
    }

    public async Task<ClinicalStaffResponseDto?> GetByUserIdAsync(int userId)
    {
        var staff = await _staffRepository.GetByUserIdAsync(userId);

        return staff == null ? null : MapToResponse(staff);
    }

    public async Task<ClinicalStaffResponseDto> CreateAccountAsync(
        CreateClinicalStaffAccountRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.FullName) ||
            string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password) ||
            string.IsNullOrWhiteSpace(request.FirstName) ||
            string.IsNullOrWhiteSpace(request.LastName) ||
            string.IsNullOrWhiteSpace(request.EmployeeCode))
        {
            throw new ArgumentException(
                "All required fields must be provided.");
        }

        if (Encoding.UTF8.GetByteCount(request.Password) > 72)
        {
            throw new ArgumentException(
                "Password cannot exceed 72 UTF-8 bytes.");
        }

        var email = request.Email.Trim().ToLowerInvariant();

        if (await _userRepository.EmailExistsAsync(email))
        {
            throw new InvalidOperationException(
                "Email already exists.");
        }

        var roleId = await _userRepository.GetRoleIdByNameAsync("ClinicalStaff");

        if (roleId == null)
        {
            throw new InvalidOperationException(
                "ClinicalStaff role was not found.");
        }

        var user = new User
        {
            RoleId = roleId.Value,
            FullName = request.FullName.Trim(),
            Email = email,
            PasswordHash = _passwordService.HashPassword(request.Password),
            Phone = request.Phone,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var staff = new Healthcare.Domain.Entities.ClinicalStaff
        {
            User = user,
            EmployeeCode = request.EmployeeCode.Trim(),
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Department = request.Department,
            Phone = request.Phone,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _staffRepository.AddAsync(staff);
        await _staffRepository.SaveChangesAsync();

        return MapToResponse(staff);
    }

    private static ClinicalStaffResponseDto MapToResponse(
        Healthcare.Domain.Entities.ClinicalStaff staff)
    {
        return new ClinicalStaffResponseDto
        {
            StaffId = staff.StaffId,
            UserId = staff.UserId,

            FullName = staff.User?.FullName ?? string.Empty,
            Email = staff.User?.Email ?? string.Empty,

            FirstName = staff.FirstName,
            LastName = staff.LastName,

            EmployeeCode = staff.EmployeeCode,
            Department = staff.Department,
            Phone = staff.Phone,

            IsActive = staff.IsActive
        };
    }
}