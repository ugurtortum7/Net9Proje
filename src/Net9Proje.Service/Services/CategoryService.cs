using Microsoft.EntityFrameworkCore;
using Net9Proje.Core.DTOs.Category;
using Net9Proje.Core.Entities;
using Net9Proje.Data;
using Net9Proje.Service.Interfaces;

namespace Net9Proje.Service.Services;

public class CategoryService : ICategoryService
{
    private readonly AppDbContext _context;

    public CategoryService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CategoryResponseDto>> GetAllAsync()
    {
        var categories = await _context.Categories.ToListAsync();
        return categories.Select(MapToResponseDto);
    }

    public async Task<CategoryResponseDto?> GetByIdAsync(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        return category == null ? null : MapToResponseDto(category);
    }

    public async Task<CategoryResponseDto> CreateAsync(CategoryCreateDto dto)
    {
        var category = new Category
        {
            Name = dto.Name,
            Description = dto.Description
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        return MapToResponseDto(category);
    }

    public async Task<CategoryResponseDto?> UpdateAsync(int id, CategoryUpdateDto dto)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null) return null;

        if (!string.IsNullOrEmpty(dto.Name))
            category.Name = dto.Name;

        if (!string.IsNullOrEmpty(dto.Description))
            category.Description = dto.Description;

        await _context.SaveChangesAsync();
        return MapToResponseDto(category);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null) return false;

        category.IsDeleted = true; // Soft delete
        await _context.SaveChangesAsync();
        return true;
    }

    private static CategoryResponseDto MapToResponseDto(Category category)
    {
        return new CategoryResponseDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            CreatedAt = category.CreatedAt,
            UpdatedAt = category.UpdatedAt
        };
    }
}
