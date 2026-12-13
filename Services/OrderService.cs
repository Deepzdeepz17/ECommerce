using ECommerceAPI.Data;
using ECommerceAPI.DTOs;
using ECommerceAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI.Services
{
    public class OrderService
    {
        private readonly AppDbContext _context;

        public OrderService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<OrderResponseDto> CheckoutAsync(int userId, CheckoutDto dto)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var cart = await _context.Carts
                    .Include(c => c.Items)
                    .ThenInclude(i => i.Product)
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                if (cart == null || !cart.Items.Any())
                    throw new ArgumentException("Your cart is empty.");

                foreach (var item in cart.Items)
                {
                    if (item.Product == null || item.Quantity < 1 ||
                        item.Product.Stock < item.Quantity)
                        throw new ArgumentException(
                            $"Insufficient stock for {item.Product?.ProductName ?? "a product"}.");
                }

                var order = new Order
                {
                    UserId = userId,
                    OrderDate = DateTime.Now,
                    OrderStatus = "Confirmed",
                    DeliveryAddress = dto.DeliveryAddress,
                    TotalAmount = cart.Items.Sum(
                        i => i.Product!.Price * i.Quantity)
                };

                foreach (var item in cart.Items)
                {
                    order.Items.Add(new OrderItem
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = item.Product!.Price
                    });

                    item.Product.Stock -= item.Quantity;
                }

                _context.Orders.Add(order);

                var payment = new Payment
                {
                    OrderId = order.OrderId,
                    PaymentMethod = dto.PaymentMethod,
                    Amount = order.TotalAmount,
                    PaymentStatus = "Completed"
                };

                _context.Payments.Add(payment);

                _context.CartItems.RemoveRange(cart.Items);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new OrderResponseDto
                {
                    OrderId = order.OrderId,
                    OrderDate = order.OrderDate,
                    TotalAmount = order.TotalAmount,
                    OrderStatus = order.OrderStatus,
                    DeliveryAddress = order.DeliveryAddress,
                    PaymentStatus = payment.PaymentStatus
                };
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
