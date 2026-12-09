
using ECommerceAPI.DTOs;
using ECommerceAPI.Models;
using ECommerceAPI.Repositories;

namespace ECommerceAPI.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repository;

        public CategoryService(ICategoryRepository repository)
        {
            _repository = repository;
        }

        // Get all categories
        public async Task<IEnumerable<CategoryResponseDto>> GetAllAsync()
        {
            var categories = await _repository.GetAllAsync();

            return categories.Select(c => MapToDto(c));
        }

        // Get category by ID
        public async Task<CategoryResponseDto?> GetByIdAsync(int id)
        {
            var category = await _repository.GetByIdAsync(id);

            if (category == null)
                return null;

            return MapToDto(category);
        }

        // Create category
        public async Task<CategoryResponseDto> CreateAsync(CategoryCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.CategoryName))
                throw new ArgumentException("Category name is required.");

            string name = dto.CategoryName.Trim();

            if (await _repository.ExistsByNameAsync(name))
                throw new InvalidOperationException("Category already exists.");

            var category = new Category
            {
                CategoryName = name,
                Description = dto.Description,
                IsActive = true
            };

            await _repository.AddAsync(category);
            await _repository.SaveChangesAsync();

            return MapToDto(category);
        }

        // Update category
        public async Task<CategoryResponseDto?> UpdateAsync(
            int id, CategoryUpdateDto dto)
        {
            var category = await _repository.GetByIdAsync(id);

            if (category == null)
                return null;

            if (string.IsNullOrWhiteSpace(dto.CategoryName))
                throw new ArgumentException("Category name is required.");

            string name = dto.CategoryName.Trim();

            if (await _repository.ExistsByNameAsync(name, id))
                throw new InvalidOperationException("Category already exists.");

            category.CategoryName = name;
            category.Description = dto.Description;
            category.IsActive = dto.IsActive;

            _repository.Update(category);
            await _repository.SaveChangesAsync();

            return MapToDto(category);
        }

        // Delete category
        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _repository.GetByIdAsync(id);

            if (category == null)
                return false;

            _repository.Delete(category);
            await _repository.SaveChangesAsync();

            return true;
        }

        // Convert Entity to Response DTO
        private static CategoryResponseDto MapToDto(Category category)
        {
            return new CategoryResponseDto
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                Description = category.Description,
                IsActive = category.IsActive
            };
        }
    }
}
