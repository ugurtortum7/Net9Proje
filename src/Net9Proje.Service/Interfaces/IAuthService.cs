using Net9Proje.Core.DTOs.Auth;
using Net9Proje.Core.DTOs.User;

namespace Net9Proje.Service.Interfaces;

public interface IAuthService
{
    Task<TokenResponseDto?> LoginAsync(LoginDto dto);
    Task<UserResponseDto> RegisterAsync(RegisterDto dto);
    string GenerateJwtToken(string username, string role, int userId);
}

