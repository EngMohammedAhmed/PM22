using System.ComponentModel.DataAnnotations;

namespace PM2.Models
{
    public class User
    {
        public int UserId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Username { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public UserRole Role { get; set; }
    }
}
