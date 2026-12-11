namespace ECommerceAPI.DTOs
{
    public class CartResponseDto
    {
        public int CartId { get; set; }
        public List<CartItemResponseDto> Items { get; set; } = new();
        public decimal Total => Items.Sum(x => x.Subtotal);
    }
}
