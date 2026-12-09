
using System.ComponentModel.DataAnnotations;

namespace ECommerceAPI.DTOs
{
    public class CategoryCreateDto
    {
        [Required]
        [StringLength(100)]
        public string CategoryName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }
    }
}
