namespace PM2.Services
{
    public class EmailService : IEmailService
    {
        private readonly ILogger<EmailService> _logger;

        public EmailService(ILogger<EmailService> logger)
        {
            _logger = logger;
        }

        public async Task SendOrderStatusUpdateAsync(string customerEmail, int orderId, string status)
        {
            // In a real implementation, you would integrate with an email service provider
            // For demo purposes, we'll just log the email
            _logger.LogInformation($"Email sent to {customerEmail}: Order {orderId} status updated to {status}");
            await Task.CompletedTask;
        }
    }
}
