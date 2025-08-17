using Microsoft.EntityFrameworkCore;
using PM2.Data;
using PM2.DTOs;
using PM2.Models;

namespace PM2.Services
{
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;

        public OrderService(ApplicationDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public async Task<OrderDto> CreateOrderAsync(CreateOrderDto createOrderDto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Validate customer exists
                var customer = await _context.Customers.FindAsync(createOrderDto.CustomerId);
                if (customer == null)
                    throw new ArgumentException("Customer not found");

                var order = new Order
                {
                    CustomerId = createOrderDto.CustomerId,
                    OrderDate = DateTime.UtcNow,
                    PaymentMethod = createOrderDto.PaymentMethod,
                    Status = OrderStatus.Pending
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                decimal orderTotal = 0;
                foreach (var itemDto in createOrderDto.OrderItems)
                {
                    var product = await _context.Products.FindAsync(itemDto.ProductId);
                    if (product == null)
                        throw new ArgumentException($"Product {itemDto.ProductId} not found");

                    if (product.Stock < itemDto.Quantity)
                        throw new InvalidOperationException($"Insufficient stock for product {product.Name}");

                    var orderItem = new OrderItem
                    {
                        OrderId = order.OrderId,
                        ProductId = itemDto.ProductId,
                        Quantity = itemDto.Quantity,
                        UnitPrice = product.Price,
                        Discount = 0 // Individual item discount can be implemented here
                    };

                    _context.OrderItems.Add(orderItem);

                    // Update stock
                    product.Stock -= itemDto.Quantity;

                    orderTotal += orderItem.UnitPrice * orderItem.Quantity;
                }

                // Apply tiered discount
                var discount = CalculateDiscount(orderTotal);
                orderTotal -= discount;

                order.TotalAmount = orderTotal;

                // Create invoice
                var invoice = new Invoice
                {
                    OrderId = order.OrderId,
                    InvoiceDate = DateTime.UtcNow,
                    TotalAmount = orderTotal
                };

                _context.Invoices.Add(invoice);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return await GetOrderAsync(order.OrderId);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<OrderDto> GetOrderAsync(int orderId)
        {
            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (order == null)
                return null;

            return new OrderDto
            {
                OrderId = order.OrderId,
                CustomerId = order.CustomerId,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                PaymentMethod = order.PaymentMethod,
                Status = order.Status,
                Customer = new CustomerDto
                {
                    CustomerId = order.Customer.CustomerId,
                    Name = order.Customer.Name,
                    Email = order.Customer.Email
                },
                OrderItems = order.OrderItems.Select(oi => new OrderItemDto
                {
                    OrderItemId = oi.OrderItemId,
                    ProductId = oi.ProductId,
                    ProductName = oi.Product.Name,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                    Discount = oi.Discount
                }).ToList()
            };
        }

        public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
        {
            var orders = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .ToListAsync();

            return orders.Select(o => new OrderDto
            {
                OrderId = o.OrderId,
                CustomerId = o.CustomerId,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                PaymentMethod = o.PaymentMethod,
                Status = o.Status,
                Customer = new CustomerDto
                {
                    CustomerId = o.Customer.CustomerId,
                    Name = o.Customer.Name,
                    Email = o.Customer.Email
                },
                OrderItems = o.OrderItems.Select(oi => new OrderItemDto
                {
                    OrderItemId = oi.OrderItemId,
                    ProductId = oi.ProductId,
                    ProductName = oi.Product.Name,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                    Discount = oi.Discount
                }).ToList()
            });
        }

        public async Task<IEnumerable<OrderDto>> GetCustomerOrdersAsync(int customerId)
        {
            var orders = await _context.Orders
                .Where(o => o.CustomerId == customerId)
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .ToListAsync();

            return orders.Select(o => new OrderDto
            {
                OrderId = o.OrderId,
                CustomerId = o.CustomerId,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                PaymentMethod = o.PaymentMethod,
                Status = o.Status,
                Customer = new CustomerDto
                {
                    CustomerId = o.Customer.CustomerId,
                    Name = o.Customer.Name,
                    Email = o.Customer.Email
                },
                OrderItems = o.OrderItems.Select(oi => new OrderItemDto
                {
                    OrderItemId = oi.OrderItemId,
                    ProductId = oi.ProductId,
                    ProductName = oi.Product.Name,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                    Discount = oi.Discount
                }).ToList()
            });
        }

        public async Task<OrderDto> UpdateOrderStatusAsync(int orderId, OrderStatus status)
        {
            var order = await _context.Orders
                .Include(o => o.Customer)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (order == null)
                return null;

            var oldStatus = order.Status;
            order.Status = status;

            await _context.SaveChangesAsync();

            // Send email notification if status changed
            if (oldStatus != status)
            {
                await _emailService.SendOrderStatusUpdateAsync(
                    order.Customer.Email,
                    order.OrderId,
                    status.ToString());
            }

            return await GetOrderAsync(orderId);
        }

        public decimal CalculateDiscount(decimal orderTotal)
        {
            if (orderTotal >= 200)
                return orderTotal * 0.10m; // 10% discount
            else if (orderTotal >= 100)
                return orderTotal * 0.05m; // 5% discount

            return 0;
        }
    }
}
