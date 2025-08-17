using PM2.Models;

namespace PM2.Services
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
