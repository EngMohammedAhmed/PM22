using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PM2.Data;
using PM2.DTOs;

namespace PM2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoicesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public InvoicesController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Get details of a specific invoice (admin only)
        /// </summary>
        [HttpGet("{invoiceId}")]
        public async Task<ActionResult<InvoiceDto>> GetInvoice(int invoiceId)
        {
            var invoice = await _context.Invoices
                .Include(i => i.Order)
                    .ThenInclude(o => o.Customer)
                .Include(i => i.Order)
                    .ThenInclude(o => o.OrderItems)
                        .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(i => i.InvoiceId == invoiceId);

            if (invoice == null)
                return NotFound();

            var invoiceDto = new InvoiceDto
            {
                InvoiceId = invoice.InvoiceId,
                OrderId = invoice.OrderId,
                InvoiceDate = invoice.InvoiceDate,
                TotalAmount = invoice.TotalAmount,
                Order = new OrderDto
                {
                    OrderId = invoice.Order.OrderId,
                    CustomerId = invoice.Order.CustomerId,
                    OrderDate = invoice.Order.OrderDate,
                    TotalAmount = invoice.Order.TotalAmount,
                    PaymentMethod = invoice.Order.PaymentMethod,
                    Status = invoice.Order.Status,
                    Customer = new CustomerDto
                    {
                        CustomerId = invoice.Order.Customer.CustomerId,
                        Name = invoice.Order.Customer.Name,
                        Email = invoice.Order.Customer.Email
                    },
                    OrderItems = invoice.Order.OrderItems.Select(oi => new OrderItemDto
                    {
                        OrderItemId = oi.OrderItemId,
                        ProductId = oi.ProductId,
                        ProductName = oi.Product.Name,
                        Quantity = oi.Quantity,
                        UnitPrice = oi.UnitPrice,
                        Discount = oi.Discount
                    }).ToList()
                }
            };

            return Ok(invoiceDto);
        }

        /// <summary>
        /// Get all invoices (admin only)
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<InvoiceDto>>> GetAllInvoices()
        {
            var invoices = await _context.Invoices
                .Include(i => i.Order)
                    .ThenInclude(o => o.Customer)
                .Select(i => new InvoiceDto
                {
                    InvoiceId = i.InvoiceId,
                    OrderId = i.OrderId,
                    InvoiceDate = i.InvoiceDate,
                    TotalAmount = i.TotalAmount,
                    Order = new OrderDto
                    {
                        OrderId = i.Order.OrderId,
                        CustomerId = i.Order.CustomerId,
                        OrderDate = i.Order.OrderDate,
                        TotalAmount = i.Order.TotalAmount,
                        PaymentMethod = i.Order.PaymentMethod,
                        Status = i.Order.Status,
                        Customer = new CustomerDto
                        {
                            CustomerId = i.Order.Customer.CustomerId,
                            Name = i.Order.Customer.Name,
                            Email = i.Order.Customer.Email
                        }
                    }
                })
                .ToListAsync();

            return Ok(invoices);
        }
    }
}

