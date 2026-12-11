using ECommerceAPI.Models;
using ECommerceAPI.DTOs;

namespace ECommerceAPI.Repositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();

        Task<Product?> GetByIdAsync(int id);

        Task AddAsync(Product product);

        void Update(Product product);

        void Delete(Product product);

        Task SaveChangesAsync();

        Task<ProductSearchResultDto> SearchAsync(ProductSearchDto searchDto);
    }
}
