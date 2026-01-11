using Net9Proje.Core.DTOs.Review;

namespace Net9Proje.Service.Interfaces;

public interface IReviewService
{
    Task<IEnumerable<ReviewResponseDto>> GetAllAsync();
    Task<ReviewResponseDto?> GetByIdAsync(int id);
    Task<IEnumerable<ReviewResponseDto>> GetByProductIdAsync(int productId);
    Task<IEnumerable<ReviewResponseDto>> GetByUserIdAsync(int userId);
    Task<ReviewResponseDto> CreateAsync(ReviewCreateDto dto);
    Task<ReviewResponseDto?> UpdateAsync(int id, ReviewUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}
