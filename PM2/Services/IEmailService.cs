namespace PM2.Services
{
    public interface IEmailService
    {
        Task SendOrderStatusUpdateAsync(string customerEmail, int orderId, string status);
    }
}
