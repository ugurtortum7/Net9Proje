using Microsoft.AspNetCore.Authorization;
using Net9Proje.Core.DTOs.Common;
using Net9Proje.Core.DTOs.User;
using Net9Proje.Service.Interfaces;

namespace Net9Proje.API.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/users")
            .WithTags("Users");

        group.MapGet("/", [Authorize] async (IUserService userService) =>
        {
            try
            {
                var users = await userService.GetAllAsync();
                return Results.Ok(ApiResponse<IEnumerable<UserResponseDto>>.SuccessResult(users, "Kullanıcılar listelendi"));
            }
            catch (Exception ex)
            {
                return Results.Json(
                    ApiResponse<object>.FailureResult($"Bir hata oluştu: {ex.Message}"),
                    statusCode: 500
                );
            }
        })
        .WithName("GetAllUsers")
        .WithOpenApi();

        group.MapGet("/{id:int}", [Authorize] async (int id, IUserService userService) =>
        {
            try
            {
                var user = await userService.GetByIdAsync(id);
                if (user == null)
                {
                    return Results.Json(
                        ApiResponse<object>.FailureResult("Kullanıcı bulunamadı"),
                        statusCode: 404
                    );
                }

                return Results.Ok(ApiResponse<UserResponseDto>.SuccessResult(user, "Kullanıcı bulundu"));
            }
            catch (Exception ex)
            {
                return Results.Json(
                    ApiResponse<object>.FailureResult($"Bir hata oluştu: {ex.Message}"),
                    statusCode: 500
                );
            }
        })
        .WithName("GetUserById")
        .WithOpenApi();

        group.MapPost("/", [Authorize(Roles = "Admin")] async (UserCreateDto dto, IUserService userService) =>
        {
            try
            {
                var user = await userService.CreateAsync(dto);
                return Results.Created($"/api/users/{user.Id}", 
                    ApiResponse<UserResponseDto>.SuccessResult(user, "Kullanıcı oluşturuldu"));
            }
            catch (Exception ex)
            {
                return Results.Json(
                    ApiResponse<object>.FailureResult($"Bir hata oluştu: {ex.Message}"),
                    statusCode: 500
                );
            }
        })
        .WithName("CreateUser")
        .WithOpenApi();

        group.MapPut("/{id:int}", [Authorize] async (int id, UserUpdateDto dto, IUserService userService) =>
        {
            try
            {
                var user = await userService.UpdateAsync(id, dto);
                if (user == null)
                {
                    return Results.Json(
                        ApiResponse<object>.FailureResult("Kullanıcı bulunamadı"),
                        statusCode: 404
                    );
                }

                return Results.Ok(ApiResponse<UserResponseDto>.SuccessResult(user, "Kullanıcı güncellendi"));
            }
            catch (Exception ex)
            {
                return Results.Json(
                    ApiResponse<object>.FailureResult($"Bir hata oluştu: {ex.Message}"),
                    statusCode: 500
                );
            }
        })
        .WithName("UpdateUser")
        .WithOpenApi();

        group.MapDelete("/{id:int}", [Authorize(Roles = "Admin")] async (int id, IUserService userService) =>
        {
            try
            {
                var result = await userService.DeleteAsync(id);
                if (!result)
                {
                    return Results.Json(
                        ApiResponse<object>.FailureResult("Kullanıcı bulunamadı"),
                        statusCode: 404
                    );
                }

                return Results.Ok(ApiResponse<object>.SuccessResult(null, "Kullanıcı silindi"));
            }
            catch (Exception ex)
            {
                return Results.Json(
                    ApiResponse<object>.FailureResult($"Bir hata oluştu: {ex.Message}"),
                    statusCode: 500
                );
            }
        })
        .WithName("DeleteUser")
        .WithOpenApi();
    }
}
