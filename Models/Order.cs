namespace ECommerceAPI.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public decimal TotalAmount { get; set; }
        public string OrderStatus { get; set; } = "Pending";
        public string DeliveryAddress { get; set; } = string.Empty;

        public User? User { get; set; }
        public List<OrderItem> Items { get; set; } = new();
        public Payment? Payment { get; set; }
    }
}
