using ECommerceAPI.DTOs;
using ECommerceAPI.Models;
using ECommerceAPI.Repositories;

namespace ECommerceAPI.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly IProductRepository _productRepository;

        public CartService(ICartRepository cartRepository, IProductRepository productRepository)
        {
            _cartRepository = cartRepository;
            _productRepository = productRepository;
        }

        public async Task<CartResponseDto> GetCartAsync(int userId)
        {
            var cart = await _cartRepository.GetByUserIdAsync(userId);
            return MapCart(cart);
        }

        public async Task<CartResponseDto> AddItemAsync(int userId, AddCartItemDto dto)
        {
            if (dto.Quantity < 1)
                throw new ArgumentException("Quantity must be at least 1.");

            var product = await _productRepository.GetByIdAsync(dto.ProductId);
            if (product == null)
                throw new ArgumentException("Product not found.");

            var cart = await _cartRepository.GetByUserIdAsync(userId);

            if (cart == null)
            {
                cart = new Cart { UserId = userId };
                await _cartRepository.AddAsync(cart);
                await _cartRepository.SaveChangesAsync();
                cart = await _cartRepository.GetByUserIdAsync(userId);
            }

            var existing = cart!.Items.FirstOrDefault(i => i.ProductId == dto.ProductId);
            var newQuantity = (existing?.Quantity ?? 0) + dto.Quantity;

            if (newQuantity > product.Stock)
                throw new ArgumentException("Requested quantity exceeds available stock.");

            if (existing == null)
                cart.Items.Add(new CartItem { ProductId = dto.ProductId, Quantity = dto.Quantity });
            else
                existing.Quantity = newQuantity;

            await _cartRepository.SaveChangesAsync();
            return MapCart(await _cartRepository.GetByUserIdAsync(userId));
        }

        public async Task<CartResponseDto?> UpdateItemAsync(int userId, int itemId, int quantity)
        {
            if (quantity < 1)
                throw new ArgumentException("Quantity must be at least 1.");

            var cart = await _cartRepository.GetByUserIdAsync(userId);
            var item = cart?.Items.FirstOrDefault(i => i.CartItemId == itemId);

            if (item == null) return null;

            var product = await _productRepository.GetByIdAsync(item.ProductId);
            if (product == null) throw new ArgumentException("Product not found.");

            if (quantity > product.Stock)
                throw new ArgumentException("Requested quantity exceeds available stock.");

            item.Quantity = quantity;
            await _cartRepository.SaveChangesAsync();

            return MapCart(await _cartRepository.GetByUserIdAsync(userId));
        }

        public async Task<bool> RemoveItemAsync(int userId, int itemId)
        {
            var cart = await _cartRepository.GetByUserIdAsync(userId);
            var item = cart?.Items.FirstOrDefault(i => i.CartItemId == itemId);

            if (item == null) return false;

            cart!.Items.Remove(item);
            await _cartRepository.SaveChangesAsync();
            return true;
        }

        private static CartResponseDto MapCart(Cart? cart)
        {
            return new CartResponseDto
            {
                CartId = cart?.CartId ?? 0,
                Items = cart?.Items.Select(i => new CartItemResponseDto
                {
                    CartItemId = i.CartItemId,
                    ProductId = i.ProductId,
                    ProductName = i.Product?.ProductName ?? string.Empty,
                    Price = i.Product?.Price ?? 0,
                    Quantity = i.Quantity
                }).ToList() ?? new()
            };
        }
    }
}
