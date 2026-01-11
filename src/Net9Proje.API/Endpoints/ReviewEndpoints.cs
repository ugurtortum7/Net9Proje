using Microsoft.AspNetCore.Authorization;
using Net9Proje.Core.DTOs.Common;
using Net9Proje.Core.DTOs.Review;
using Net9Proje.Service.Interfaces;

namespace Net9Proje.API.Endpoints;

public static class ReviewEndpoints
{
    public static void MapReviewEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/reviews")
            .WithTags("Reviews");

        group.MapGet("/", async (IReviewService reviewService) =>
        {
            try
            {
                var reviews = await reviewService.GetAllAsync();
                return Results.Ok(ApiResponse<IEnumerable<ReviewResponseDto>>.SuccessResult(reviews, "Yorumlar listelendi"));
            }
            catch (Exception ex)
            {
                return Results.Json(
                    ApiResponse<object>.FailureResult($"Bir hata oluştu: {ex.Message}"),
                    statusCode: 500
                );
            }
        })
        .WithName("GetAllReviews")
        .WithOpenApi();

        group.MapGet("/{id:int}", async (int id, IReviewService reviewService) =>
        {
            try
            {
                var review = await reviewService.GetByIdAsync(id);
                if (review == null)
                {
                    return Results.Json(
                        ApiResponse<object>.FailureResult("Yorum bulunamadı"),
                        statusCode: 404
                    );
                }

                return Results.Ok(ApiResponse<ReviewResponseDto>.SuccessResult(review, "Yorum bulundu"));
            }
            catch (Exception ex)
            {
                return Results.Json(
                    ApiResponse<object>.FailureResult($"Bir hata oluştu: {ex.Message}"),
                    statusCode: 500
                );
            }
        })
        .WithName("GetReviewById")
        .WithOpenApi();

        group.MapGet("/product/{productId:int}", async (int productId, IReviewService reviewService) =>
        {
            try
            {
                var reviews = await reviewService.GetByProductIdAsync(productId);
                return Results.Ok(ApiResponse<IEnumerable<ReviewResponseDto>>.SuccessResult(reviews, "Ürüne ait yorumlar listelendi"));
            }
            catch (Exception ex)
            {
                return Results.Json(
                    ApiResponse<object>.FailureResult($"Bir hata oluştu: {ex.Message}"),
                    statusCode: 500
                );
            }
        })
        .WithName("GetReviewsByProduct")
        .WithOpenApi();

        group.MapGet("/user/{userId:int}", async (int userId, IReviewService reviewService) =>
        {
            try
            {
                var reviews = await reviewService.GetByUserIdAsync(userId);
                return Results.Ok(ApiResponse<IEnumerable<ReviewResponseDto>>.SuccessResult(reviews, "Kullanıcıya ait yorumlar listelendi"));
            }
            catch (Exception ex)
            {
                return Results.Json(
                    ApiResponse<object>.FailureResult($"Bir hata oluştu: {ex.Message}"),
                    statusCode: 500
                );
            }
        })
        .WithName("GetReviewsByUser")
        .WithOpenApi();

        group.MapPost("/", [Authorize] async (ReviewCreateDto dto, IReviewService reviewService) =>
        {
            try
            {
                var review = await reviewService.CreateAsync(dto);
                return Results.Created($"/api/reviews/{review.Id}", 
                    ApiResponse<ReviewResponseDto>.SuccessResult(review, "Yorum oluşturuldu"));
            }
            catch (Exception ex)
            {
                return Results.Json(
                    ApiResponse<object>.FailureResult($"Bir hata oluştu: {ex.Message}"),
                    statusCode: 500
                );
            }
        })
        .WithName("CreateReview")
        .WithOpenApi();

        group.MapPut("/{id:int}", [Authorize] async (int id, ReviewUpdateDto dto, IReviewService reviewService) =>
        {
            try
            {
                var review = await reviewService.UpdateAsync(id, dto);
                if (review == null)
                {
                    return Results.Json(
                        ApiResponse<object>.FailureResult("Yorum bulunamadı"),
                        statusCode: 404
                    );
                }

                return Results.Ok(ApiResponse<ReviewResponseDto>.SuccessResult(review, "Yorum güncellendi"));
            }
            catch (Exception ex)
            {
                return Results.Json(
                    ApiResponse<object>.FailureResult($"Bir hata oluştu: {ex.Message}"),
                    statusCode: 500
                );
            }
        })
        .WithName("UpdateReview")
        .WithOpenApi();

        group.MapDelete("/{id:int}", [Authorize] async (int id, IReviewService reviewService) =>
        {
            try
            {
                var result = await reviewService.DeleteAsync(id);
                if (!result)
                {
                    return Results.Json(
                        ApiResponse<object>.FailureResult("Yorum bulunamadı"),
                        statusCode: 404
                    );
                }

                return Results.Ok(ApiResponse<object>.SuccessResult(null, "Yorum silindi"));
            }
            catch (Exception ex)
            {
                return Results.Json(
                    ApiResponse<object>.FailureResult($"Bir hata oluştu: {ex.Message}"),
                    statusCode: 500
                );
            }
        })
        .WithName("DeleteReview")
        .WithOpenApi();
    }
}
