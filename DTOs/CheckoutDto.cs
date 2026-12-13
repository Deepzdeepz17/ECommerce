using System.ComponentModel.DataAnnotations;

namespace ECommerceAPI.DTOs
{
    public class CheckoutDto
    {
        [Required]
        [StringLength(500)]
        public string DeliveryAddress { get; set; } = string.Empty;

        [Required]
        public string PaymentMethod { get; set; } = "UPI";
    }
}
