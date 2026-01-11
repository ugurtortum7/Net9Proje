using Microsoft.EntityFrameworkCore;
using Net9Proje.Core.DTOs.Review;
using Net9Proje.Core.Entities;
using Net9Proje.Data;
using Net9Proje.Service.Interfaces;

namespace Net9Proje.Service.Services;

public class ReviewService : IReviewService
{
    private readonly AppDbContext _context;

    public ReviewService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ReviewResponseDto>> GetAllAsync()
    {
        var reviews = await _context.Reviews
            .Include(r => r.User)
            .Include(r => r.Product)
            .ToListAsync();
        return reviews.Select(MapToResponseDto);
    }

    public async Task<ReviewResponseDto?> GetByIdAsync(int id)
    {
        var review = await _context.Reviews
            .Include(r => r.User)
            .Include(r => r.Product)
            .FirstOrDefaultAsync(r => r.Id == id);
        return review == null ? null : MapToResponseDto(review);
    }

    public async Task<IEnumerable<ReviewResponseDto>> GetByProductIdAsync(int productId)
    {
        var reviews = await _context.Reviews
            .Include(r => r.User)
            .Include(r => r.Product)
            .Where(r => r.ProductId == productId)
            .ToListAsync();
        return reviews.Select(MapToResponseDto);
    }

    public async Task<IEnumerable<ReviewResponseDto>> GetByUserIdAsync(int userId)
    {
        var reviews = await _context.Reviews
            .Include(r => r.User)
            .Include(r => r.Product)
            .Where(r => r.UserId == userId)
            .ToListAsync();
        return reviews.Select(MapToResponseDto);
    }

    public async Task<ReviewResponseDto> CreateAsync(ReviewCreateDto dto)
    {
        var review = new Review
        {
            Rating = dto.Rating,
            Comment = dto.Comment,
            UserId = dto.UserId,
            ProductId = dto.ProductId
        };

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        // Reload with navigation properties
        await _context.Entry(review).Reference(r => r.User).LoadAsync();
        await _context.Entry(review).Reference(r => r.Product).LoadAsync();

        return MapToResponseDto(review);
    }

    public async Task<ReviewResponseDto?> UpdateAsync(int id, ReviewUpdateDto dto)
    {
        var review = await _context.Reviews
            .Include(r => r.User)
            .Include(r => r.Product)
            .FirstOrDefaultAsync(r => r.Id == id);
        
        if (review == null) return null;

        if (dto.Rating.HasValue)
            review.Rating = dto.Rating.Value;

        if (!string.IsNullOrEmpty(dto.Comment))
            review.Comment = dto.Comment;

        await _context.SaveChangesAsync();
        return MapToResponseDto(review);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review == null) return false;

        review.IsDeleted = true; // Soft delete
        await _context.SaveChangesAsync();
        return true;
    }

    private static ReviewResponseDto MapToResponseDto(Review review)
    {
        return new ReviewResponseDto
        {
            Id = review.Id,
            Rating = review.Rating,
            Comment = review.Comment,
            UserId = review.UserId,
            Username = review.User?.Username ?? string.Empty,
            ProductId = review.ProductId,
            ProductName = review.Product?.Name ?? string.Empty,
            CreatedAt = review.CreatedAt,
            UpdatedAt = review.UpdatedAt
        };
    }
}
