using Healthcare.Application.Features.Auth.DTOs;
using Healthcare.Domain.Entities;

namespace Healthcare.Application.Interfaces;

public interface IJwtService
{
    JwtTokenResultDto GenerateToken(User user);
}