using Microsoft.AspNetCore.Authorization;
using Net9Proje.Core.DTOs.Common;
using Net9Proje.Core.DTOs.Product;
using Net9Proje.Service.Interfaces;

namespace Net9Proje.API.Endpoints;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/products")
            .WithTags("Products");

        group.MapGet("/", async (IProductService productService) =>
        {
            try
            {
                var products = await productService.GetAllAsync();
                return Results.Ok(ApiResponse<IEnumerable<ProductResponseDto>>.SuccessResult(products, "Ürünler listelendi"));
            }
            catch (Exception ex)
            {
                return Results.Json(
                    ApiResponse<object>.FailureResult($"Bir hata oluştu: {ex.Message}"),
                    statusCode: 500
                );
            }
        })
        .WithName("GetAllProducts")
        .WithOpenApi();

        group.MapGet("/{id:int}", async (int id, IProductService productService) =>
        {
            try
            {
                var product = await productService.GetByIdAsync(id);
                if (product == null)
                {
                    return Results.Json(
                        ApiResponse<object>.FailureResult("Ürün bulunamadı"),
                        statusCode: 404
                    );
                }

                return Results.Ok(ApiResponse<ProductResponseDto>.SuccessResult(product, "Ürün bulundu"));
            }
            catch (Exception ex)
            {
                return Results.Json(
                    ApiResponse<object>.FailureResult($"Bir hata oluştu: {ex.Message}"),
                    statusCode: 500
                );
            }
        })
        .WithName("GetProductById")
        .WithOpenApi();

        group.MapGet("/category/{categoryId:int}", async (int categoryId, IProductService productService) =>
        {
            try
            {
                var products = await productService.GetByCategoryIdAsync(categoryId);
                return Results.Ok(ApiResponse<IEnumerable<ProductResponseDto>>.SuccessResult(products, "Kategoriye ait ürünler listelendi"));
            }
            catch (Exception ex)
            {
                return Results.Json(
                    ApiResponse<object>.FailureResult($"Bir hata oluştu: {ex.Message}"),
                    statusCode: 500
                );
            }
        })
        .WithName("GetProductsByCategory")
        .WithOpenApi();

        group.MapPost("/", [Authorize(Roles = "Admin")] async (ProductCreateDto dto, IProductService productService) =>
        {
            try
            {
                var product = await productService.CreateAsync(dto);
                return Results.Created($"/api/products/{product.Id}", 
                    ApiResponse<ProductResponseDto>.SuccessResult(product, "Ürün oluşturuldu"));
            }
            catch (Exception ex)
            {
                return Results.Json(
                    ApiResponse<object>.FailureResult($"Bir hata oluştu: {ex.Message}"),
                    statusCode: 500
                );
            }
        })
        .WithName("CreateProduct")
        .WithOpenApi();

        group.MapPut("/{id:int}", [Authorize(Roles = "Admin")] async (int id, ProductUpdateDto dto, IProductService productService) =>
        {
            try
            {
                var product = await productService.UpdateAsync(id, dto);
                if (product == null)
                {
                    return Results.Json(
                        ApiResponse<object>.FailureResult("Ürün bulunamadı"),
                        statusCode: 404
                    );
                }

                return Results.Ok(ApiResponse<ProductResponseDto>.SuccessResult(product, "Ürün güncellendi"));
            }
            catch (Exception ex)
            {
                return Results.Json(
                    ApiResponse<object>.FailureResult($"Bir hata oluştu: {ex.Message}"),
                    statusCode: 500
                );
            }
        })
        .WithName("UpdateProduct")
        .WithOpenApi();

        group.MapDelete("/{id:int}", [Authorize(Roles = "Admin")] async (int id, IProductService productService) =>
        {
            try
            {
                var result = await productService.DeleteAsync(id);
                if (!result)
                {
                    return Results.Json(
                        ApiResponse<object>.FailureResult("Ürün bulunamadı"),
                        statusCode: 404
                    );
                }

                return Results.Ok(ApiResponse<object>.SuccessResult(null, "Ürün silindi"));
            }
            catch (Exception ex)
            {
                return Results.Json(
                    ApiResponse<object>.FailureResult($"Bir hata oluştu: {ex.Message}"),
                    statusCode: 500
                );
            }
        })
        .WithName("DeleteProduct")
        .WithOpenApi();
    }
}
