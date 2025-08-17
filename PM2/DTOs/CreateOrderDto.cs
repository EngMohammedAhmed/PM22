using PM2.Models;
using System.ComponentModel.DataAnnotations;

namespace PM2.DTOs
{
    public class CreateOrderDto
    {
        [Required]
        public int CustomerId { get; set; }

        [Required]
        public PaymentMethod PaymentMethod { get; set; }

        [Required]
        [MinLength(1)]
        public List<CreateOrderItemDto> OrderItems { get; set; }
    }
}
