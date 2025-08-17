using PM2.Models;

namespace PM2.DTOs
{
    public class OrderDto
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public OrderStatus Status { get; set; }
        public CustomerDto Customer { get; set; }
        public List<OrderItemDto> OrderItems { get; set; }
    }
}
