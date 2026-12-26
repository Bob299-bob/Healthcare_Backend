using Healthcare.Application.DTOs.Common;
using Healthcare.Application.Features.Providers.DTOs;
using Healthcare.Application.Interfaces;
using Healthcare.Application.Interfaces.Repositories;
using Healthcare.Domain.Entities;
using System.Text;

namespace Healthcare.Application.Features.Providers.Services;

public class ProviderService : IProviderService
{
    private readonly IProviderRepository _providerRepository;
    private readonly IUserRepository _userRepository;
    private readonly IPasswordService _passwordService;

    public ProviderService(
        IProviderRepository providerRepository,
        IUserRepository userRepository,
        IPasswordService passwordService)
    {
        _providerRepository = providerRepository;
        _userRepository = userRepository;
        _passwordService = passwordService;
    }

    public async Task<IEnumerable<ProviderResponseDto>> GetAllAsync()
    {
        var providers = await _providerRepository.GetAllAsync();

        return providers.Select(MapToResponse);
    }

    public async Task<PagedResponseDto<ProviderResponseDto>> GetPagedAsync(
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

        var result = await _providerRepository.GetPagedAsync(
            pageNumber,
            pageSize);

        var totalPages = (int)Math.Ceiling(
            result.TotalCount / (double)pageSize);

        return new PagedResponseDto<ProviderResponseDto>
        {
            Items = result.Items.Select(MapToResponse),
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = result.TotalCount,
            TotalPages = totalPages
        };
    }

    public async Task<ProviderResponseDto?> GetByIdAsync(int providerId)
    {
        var provider = await _providerRepository.GetByIdAsync(providerId);

        return provider == null ? null : MapToResponse(provider);
    }

    public async Task<ProviderResponseDto?> GetByUserIdAsync(int userId)
    {
        var provider = await _providerRepository.GetByUserIdAsync(userId);

        return provider == null ? null : MapToResponse(provider);
    }

    public async Task<ProviderResponseDto> CreateAccountAsync(
        CreateProviderAccountRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.FullName) ||
            string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password) ||
            string.IsNullOrWhiteSpace(request.FirstName) ||
            string.IsNullOrWhiteSpace(request.LastName) ||
            string.IsNullOrWhiteSpace(request.LicenseNumber))
        {
            throw new ArgumentException(
                "All required fields must be provided.");
        }

        if (request.SpecializationId <= 0)
        {
            throw new ArgumentException(
                "A valid specialization is required.");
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

        var roleId = await _userRepository.GetRoleIdByNameAsync("Provider");

        if (roleId == null)
        {
            throw new InvalidOperationException(
                "Provider role was not found.");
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

        var provider = new Provider
        {
            User = user,
            SpecializationId = request.SpecializationId,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            LicenseNumber = request.LicenseNumber.Trim(),
            Phone = request.Phone,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _providerRepository.AddAsync(provider);
        await _providerRepository.SaveChangesAsync();

        return MapToResponse(provider);
    }

    private static ProviderResponseDto MapToResponse(Provider provider)
    {
        return new ProviderResponseDto
        {
            ProviderId = provider.ProviderId,
            UserId = provider.UserId,

            FullName = provider.User?.FullName ?? string.Empty,
            Email = provider.User?.Email ?? string.Empty,

            FirstName = provider.FirstName,
            LastName = provider.LastName,

            SpecializationId = provider.SpecializationId,
            SpecializationName =
                provider.Specialization?.SpecializationName ?? string.Empty,

            LicenseNumber = provider.LicenseNumber,
            Phone = provider.Phone,
            IsActive = provider.IsActive,
            IsAccountActive = provider.User?.IsActive ?? false
        };
    }
}
