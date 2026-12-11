using ECommerceAPI.DTOs;

namespace ECommerceAPI.Services
{
    public interface ICartService
    {
        Task<CartResponseDto> GetCartAsync(int userId);
        Task<CartResponseDto> AddItemAsync(int userId, AddCartItemDto dto);
        Task<CartResponseDto?> UpdateItemAsync(int userId, int itemId, int quantity);
        Task<bool> RemoveItemAsync(int userId, int itemId);
    }
}
