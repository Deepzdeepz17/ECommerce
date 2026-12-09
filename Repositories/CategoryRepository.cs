
using ECommerceAPI.Data;
using ECommerceAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;

        public CategoryRepository(AppDbContext context)
        {
            _context = context;
        }

        // Get all categories
        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _context.Categories.ToListAsync();
        }

        // Get category by ID
        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories.FindAsync(id);
        }

        // Check for duplicate category name
        public async Task<bool> ExistsByNameAsync(
            string categoryName,
            int? excludeCategoryId = null)
        {
            return await _context.Categories.AnyAsync(c =>
                c.CategoryName == categoryName &&
                (!excludeCategoryId.HasValue ||
                 c.CategoryId != excludeCategoryId.Value));
        }

        // Add a category
        public async Task AddAsync(Category category)
        {
            await _context.Categories.AddAsync(category);
        }

        // Update a category
        public void Update(Category category)
        {
            _context.Categories.Update(category);
        }

        // Delete a category
        public void Delete(Category category)
        {
            _context.Categories.Remove(category);
        }

        // Save changes to database
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
