using PM2.Models;
using System.ComponentModel.DataAnnotations;

namespace PM2.DTOs
{
    public class RegisterDto
    {
        [Required]
        [MaxLength(50)]
        public string Username { get; set; }

        [Required]
        [MinLength(6)]
        public string Password { get; set; }

        public UserRole Role { get; set; } = UserRole.Customer;
    }
}
