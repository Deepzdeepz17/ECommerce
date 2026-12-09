
using ECommerceAPI.DTOs;

namespace ECommerceAPI.Services
{
    public interface ICategoryService
    {
        // Get all categories
        Task<IEnumerable<CategoryResponseDto>> GetAllAsync();

        // Get category by ID
        Task<CategoryResponseDto?> GetByIdAsync(int id);

        // Create a new category
        Task<CategoryResponseDto> CreateAsync(CategoryCreateDto dto);

        // Update an existing category
        Task<CategoryResponseDto?> UpdateAsync(
            int id,
            CategoryUpdateDto dto);

        // Delete a category
        Task<bool> DeleteAsync(int id);
    }
}
