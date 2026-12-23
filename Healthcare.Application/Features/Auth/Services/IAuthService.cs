using Healthcare.Application.Features.Auth.DTOs;

namespace Healthcare.Application.Features.Auth.Services;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginRequestDto request);
}