using System.ComponentModel.DataAnnotations;

namespace ECommerceAPI.DTOs
{
    public class AddCartItemDto
    {
        [Required]
        public int ProductId { get; set; }

        [Range(1, 1000)]
        public int Quantity { get; set; } = 1;
    }
}
