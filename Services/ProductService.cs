using ECommerceAPI.DTOs;
using ECommerceAPI.Models;
using ECommerceAPI.Repositories;

namespace ECommerceAPI.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;

        public ProductService(
            IProductRepository productRepository,
            ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<IEnumerable<ProductResponseDto>> GetAllAsync()
        {
            var products = await _productRepository.GetAllAsync();
            return products.Select(MapToDto);
        }

        public async Task<ProductResponseDto?> GetByIdAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            return product == null ? null : MapToDto(product);
        }

        public async Task<ProductResponseDto> CreateAsync(ProductCreateDto dto)
        {
            ValidateProduct(dto.ProductName, dto.Price, dto.Stock);

            var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);

            if (category == null)
                throw new ArgumentException("Category does not exist.");

            var product = new Product
            {
                ProductName = dto.ProductName.Trim(),
                Description = dto.Description,
                Price = dto.Price,
                Stock = dto.Stock,
                CategoryId = dto.CategoryId
            };

            await _productRepository.AddAsync(product);
            await _productRepository.SaveChangesAsync();

            product.Category = category;
            return MapToDto(product);
        }

        public async Task<ProductResponseDto?> UpdateAsync(
            int id, ProductUpdateDto dto)
        {
            var product = await _productRepository.GetByIdAsync(id);

            if (product == null)
                return null;

            ValidateProduct(dto.ProductName, dto.Price, dto.Stock);

            var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);

            if (category == null)
                throw new ArgumentException("Category does not exist.");

            product.ProductName = dto.ProductName.Trim();
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.Stock = dto.Stock;
            product.CategoryId = dto.CategoryId;
            product.Category = category;

            _productRepository.Update(product);
            await _productRepository.SaveChangesAsync();

            return MapToDto(product);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);

            if (product == null)
                return false;

            _productRepository.Delete(product);
            await _productRepository.SaveChangesAsync();

            return true;
        }

        public async Task<ProductSearchResponseDto> SearchAsync(
            ProductSearchDto searchDto)
        {
            if (searchDto.MinPrice < 0 || searchDto.MaxPrice < 0)
                throw new ArgumentException("Price cannot be negative.");

            if (searchDto.MinPrice.HasValue &&
                searchDto.MaxPrice.HasValue &&
                searchDto.MinPrice > searchDto.MaxPrice)
                throw new ArgumentException(
                    "Minimum price cannot exceed maximum price.");

            var result = await _productRepository.SearchAsync(searchDto);

            return new ProductSearchResponseDto
            {
                Products = result.Products.Select(MapToDto).ToList(),
                TotalCount = result.TotalCount,
                PageNumber = result.PageNumber,
                PageSize = result.PageSize
            };
        }

        private static void ValidateProduct(
            string productName, decimal price, int stock)
        {
            if (string.IsNullOrWhiteSpace(productName))
                throw new ArgumentException("Product name is required.");

            if (price <= 0)
                throw new ArgumentException(
                    "Price must be greater than zero.");

            if (stock < 0)
                throw new ArgumentException("Stock cannot be negative.");
        }

        private static ProductResponseDto MapToDto(Product product)
        {
            return new ProductResponseDto
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock,
                CategoryId = product.CategoryId,
                CategoryName = product.Category?.CategoryName ?? string.Empty
            };
        }
    }
}
