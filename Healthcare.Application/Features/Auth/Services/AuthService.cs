using Healthcare.Application.Features.Auth.DTOs;
using Healthcare.Application.Interfaces;
using Healthcare.Application.Interfaces.Repositories;

namespace Healthcare.Application.Features.Auth.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordService _passwordService;
    private readonly IJwtService _jwtService;

    public AuthService(
        IUserRepository userRepository,
        IPasswordService passwordService,
        IJwtService jwtService)
    {
        _userRepository = userRepository;
        _passwordService = passwordService;
        _jwtService = jwtService;
    }

    public async Task<LoginResponseDto?> LoginAsync(
        LoginRequestDto request)
    {
        // Find user by email
        var user = await _userRepository.GetByEmailAsync(
            request.Email.Trim());

        // Check user exists and is active
        if (user == null || !user.IsActive)
        {
            return null;
        }

        // Verify password
        bool isPasswordValid = _passwordService.VerifyPassword(
            request.Password,
            user.PasswordHash);

        if (!isPasswordValid)
        {
            return null;
        }

        // Generate JWT token
        var tokenResult = _jwtService.GenerateToken(user);

        // Prepare login response
        return new LoginResponseDto
        {
            UserId = user.UserId,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role.RoleName,
            AccessToken = tokenResult.AccessToken,
            ExpiresAt = tokenResult.ExpiresAt
        };
    }
}