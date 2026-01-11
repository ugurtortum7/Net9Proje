using Microsoft.AspNetCore.Authorization;
using Net9Proje.Core.DTOs.Category;
using Net9Proje.Core.DTOs.Common;
using Net9Proje.Service.Interfaces;

namespace Net9Proje.API.Endpoints;

public static class CategoryEndpoints
{
    public static void MapCategoryEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/categories")
            .WithTags("Categories");

        group.MapGet("/", async (ICategoryService categoryService) =>
        {
            try
            {
                var categories = await categoryService.GetAllAsync();
                return Results.Ok(ApiResponse<IEnumerable<CategoryResponseDto>>.SuccessResult(categories, "Kategoriler listelendi"));
            }
            catch (Exception ex)
            {
                return Results.Json(
                    ApiResponse<object>.FailureResult($"Bir hata oluştu: {ex.Message}"),
                    statusCode: 500
                );
            }
        })
        .WithName("GetAllCategories")
        .WithOpenApi();

        group.MapGet("/{id:int}", async (int id, ICategoryService categoryService) =>
        {
            try
            {
                var category = await categoryService.GetByIdAsync(id);
                if (category == null)
                {
                    return Results.Json(
                        ApiResponse<object>.FailureResult("Kategori bulunamadı"),
                        statusCode: 404
                    );
                }

                return Results.Ok(ApiResponse<CategoryResponseDto>.SuccessResult(category, "Kategori bulundu"));
            }
            catch (Exception ex)
            {
                return Results.Json(
                    ApiResponse<object>.FailureResult($"Bir hata oluştu: {ex.Message}"),
                    statusCode: 500
                );
            }
        })
        .WithName("GetCategoryById")
        .WithOpenApi();

        group.MapPost("/", [Authorize(Roles = "Admin")] async (CategoryCreateDto dto, ICategoryService categoryService) =>
        {
            try
            {
                var category = await categoryService.CreateAsync(dto);
                return Results.Created($"/api/categories/{category.Id}", 
                    ApiResponse<CategoryResponseDto>.SuccessResult(category, "Kategori oluşturuldu"));
            }
            catch (Exception ex)
            {
                return Results.Json(
                    ApiResponse<object>.FailureResult($"Bir hata oluştu: {ex.Message}"),
                    statusCode: 500
                );
            }
        })
        .WithName("CreateCategory")
        .WithOpenApi();

        group.MapPut("/{id:int}", [Authorize(Roles = "Admin")] async (int id, CategoryUpdateDto dto, ICategoryService categoryService) =>
        {
            try
            {
                var category = await categoryService.UpdateAsync(id, dto);
                if (category == null)
                {
                    return Results.Json(
                        ApiResponse<object>.FailureResult("Kategori bulunamadı"),
                        statusCode: 404
                    );
                }

                return Results.Ok(ApiResponse<CategoryResponseDto>.SuccessResult(category, "Kategori güncellendi"));
            }
            catch (Exception ex)
            {
                return Results.Json(
                    ApiResponse<object>.FailureResult($"Bir hata oluştu: {ex.Message}"),
                    statusCode: 500
                );
            }
        })
        .WithName("UpdateCategory")
        .WithOpenApi();

        group.MapDelete("/{id:int}", [Authorize(Roles = "Admin")] async (int id, ICategoryService categoryService) =>
        {
            try
            {
                var result = await categoryService.DeleteAsync(id);
                if (!result)
                {
                    return Results.Json(
                        ApiResponse<object>.FailureResult("Kategori bulunamadı"),
                        statusCode: 404
                    );
                }

                return Results.Ok(ApiResponse<object>.SuccessResult(null, "Kategori silindi"));
            }
            catch (Exception ex)
            {
                return Results.Json(
                    ApiResponse<object>.FailureResult($"Bir hata oluştu: {ex.Message}"),
                    statusCode: 500
                );
            }
        })
        .WithName("DeleteCategory")
        .WithOpenApi();
    }
}
