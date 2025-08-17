using PM2.Models;
using System.ComponentModel.DataAnnotations;

namespace PM2.DTOs
{
    public class UpdateOrderStatusDto
    {
        [Required]
        public OrderStatus Status { get; set; }
    }
}
