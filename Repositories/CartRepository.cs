using ECommerceAPI.Data;
using ECommerceAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI.Repositories
{
    public class CartRepository : ICartRepository
    {
        private readonly AppDbContext _context;

        public CartRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<Cart?> GetByUserIdAsync(int userId) =>
            _context.Carts
                .Include(c => c.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

        public Task<Cart?> GetByIdAsync(int cartId) =>
            _context.Carts
                .Include(c => c.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.CartId == cartId);

        public async Task AddAsync(Cart cart) =>
            await _context.Carts.AddAsync(cart);

        public Task SaveChangesAsync() =>
            _context.SaveChangesAsync();
    }
}
