namespace Healthcare.Application.Features.Auth.DTOs;

public class JwtTokenResultDto
{
    public string AccessToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}