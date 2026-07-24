using AuthService.Models;

namespace AuthService.Services;

public interface IJwtTokenService
{
    AuthResponse GenerateToken(User user);
    public string GenerateRefreshToken();
}