using PM2.DTOs;
using PM2.Models;

namespace PM2.Services
{
    public interface IOrderService
    {
        Task<OrderDto> CreateOrderAsync(CreateOrderDto createOrderDto);
        Task<OrderDto> GetOrderAsync(int orderId);
        Task<IEnumerable<OrderDto>> GetAllOrdersAsync();
        Task<IEnumerable<OrderDto>> GetCustomerOrdersAsync(int customerId);
        Task<OrderDto> UpdateOrderStatusAsync(int orderId, OrderStatus status);
        decimal CalculateDiscount(decimal orderTotal);
    }
}
