using PM2.Models;

namespace PM2.DTOs
{
    public class UserDto
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public UserRole Role { get; set; }
    }
}
