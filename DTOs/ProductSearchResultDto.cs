using ECommerceAPI.Models;

namespace ECommerceAPI.DTOs
{
    public class ProductSearchResultDto
    {
        public List<Product> Products { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
