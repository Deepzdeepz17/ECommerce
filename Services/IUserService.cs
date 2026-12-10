
using ECommerceAPI.DTOs;

namespace ECommerceAPI.Services
{
    public interface IUserService
    {
        Task<bool> RegisterAsync(UserRegisterDto dto);
    }
}