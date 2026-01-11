using Net9Proje.Core.DTOs.Auth;
using Net9Proje.Core.DTOs.Common;
using Net9Proje.Service.Interfaces;

namespace Net9Proje.API.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/auth")
            .WithTags("Authentication");

        group.MapPost("/login", async (LoginDto dto, IAuthService authService) =>
        {
            try
            {
                var result = await authService.LoginAsync(dto);
                if (result == null)
                {
                    return Results.Json(
                        ApiResponse<object>.FailureResult("Kullanıcı adı veya şifre hatalı"),
                        statusCode: 401
                    );
                }

                return Results.Ok(ApiResponse<TokenResponseDto>.SuccessResult(result, "Giriş başarılı"));
            }
            catch (Exception ex)
            {
                return Results.Json(
                    ApiResponse<object>.FailureResult($"Bir hata oluştu: {ex.Message}"),
                    statusCode: 500
                );
            }
        })
        .WithName("Login")
        .WithOpenApi();

        group.MapPost("/register", async (RegisterDto dto, IAuthService authService) =>
        {
            try
            {
                var result = await authService.RegisterAsync(dto);
                return Results.Created($"/api/users/{result.Id}", 
                    ApiResponse<Net9Proje.Core.DTOs.User.UserResponseDto>.SuccessResult(result, "Kayıt başarılı"));
            }
            catch (Exception ex)
            {
                return Results.Json(
                    ApiResponse<object>.FailureResult($"Bir hata oluştu: {ex.Message}"),
                    statusCode: 500
                );
            }
        })
        .WithName("Register")
        .WithOpenApi();
    }
}
