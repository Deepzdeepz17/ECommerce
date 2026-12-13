using System.Security.Claims;
using ECommerceAPI.DTOs;
using ECommerceAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ECommerceAPI.Data;

namespace ECommerceAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly OrderService _orderService;
        private readonly AppDbContext _context;

        public OrdersController(OrderService orderService, AppDbContext context)
        {
            _orderService = orderService;
            _context = context;
        }

        private int UserId =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout(CheckoutDto dto)
        {
            try
            {
                return Ok(await _orderService.CheckoutAsync(UserId, dto));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            var orders = await _context.Orders
                .Where(o => o.UserId == UserId)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderDate,
                    o.TotalAmount,
                    o.OrderStatus
                })
                .ToListAsync();

            return Ok(orders);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                .Include(o => o.Payment)
                .FirstOrDefaultAsync(o => o.OrderId == id && o.UserId == UserId);

            if (order == null) return NotFound();

            return Ok(new
            {
                order.OrderId,
                order.OrderDate,
                order.TotalAmount,
                order.OrderStatus,
                order.DeliveryAddress,
                Items = order.Items.Select(i => new
                {
                    i.ProductId,
                    ProductName = i.Product!.ProductName,
                    i.Quantity,
                    i.UnitPrice,
                    Subtotal = i.Quantity * i.UnitPrice
                }),
                PaymentStatus = order.Payment?.PaymentStatus
            });
        }

        [HttpPut("{id}/cancel")]
        public async Task<IActionResult> CancelOrder(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.OrderId == id && o.UserId == UserId);

            if (order == null) return NotFound();

            if (order.OrderStatus != "Pending" && order.OrderStatus != "Confirmed")
                return BadRequest(new { message = "This order cannot be cancelled." });

            await using var transaction = await _context.Database.BeginTransactionAsync();

            foreach (var item in order.Items)
            {
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product != null) product.Stock += item.Quantity;
            }

            order.OrderStatus = "Cancelled";
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return Ok(new { message = "Order cancelled successfully." });
        }
    }
}
