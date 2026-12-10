
using ECommerceAPI.DTOs;
using ECommerceAPI.Models;
using ECommerceAPI.Repositories;

namespace ECommerceAPI.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        private readonly JwtService _jwtService;

        public UserService(
            IUserRepository repository,
            JwtService jwtService)
        {
            _repository = repository;
            _jwtService = jwtService;
        }

        public async Task<bool> RegisterAsync(UserRegisterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new ArgumentException("Name is required.");

            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new ArgumentException("Email is required.");

            if (string.IsNullOrWhiteSpace(dto.Password) ||
                dto.Password.Length < 8)
                throw new ArgumentException(
                    "Password must contain at least 8 characters.");

            string email = dto.Email.Trim().ToLowerInvariant();

            if (await _repository.GetByEmailAsync(email) != null)
                return false;

            var user = new User
            {
                Name = dto.Name.Trim(),
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = "Customer",
                IsActive = true
            };

            await _repository.AddAsync(user);
            await _repository.SaveChangesAsync();

            return true;
        }

        public async Task<AuthResponseDto?> LoginAsync(UserLoginDto dto)
        {
            string email = dto.Email.Trim().ToLowerInvariant();

            var user = await _repository.GetByEmailAsync(email);

            if (user == null || !user.IsActive)
                return null;

            bool passwordValid = BCrypt.Net.BCrypt.Verify(
                dto.Password,
                user.PasswordHash);

            if (!passwordValid)
                return null;

            return new AuthResponseDto
            {
                Token = _jwtService.GenerateToken(user),
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            };
        }
    }
}
