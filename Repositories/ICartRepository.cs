using ECommerceAPI.Models;

namespace ECommerceAPI.Repositories
{
    public interface ICartRepository
    {
        Task<Cart?> GetByUserIdAsync(int userId);
        Task<Cart?> GetByIdAsync(int cartId);
        Task AddAsync(Cart cart);
        Task SaveChangesAsync();
    }
}
