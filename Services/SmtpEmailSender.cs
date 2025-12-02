using System.Threading.Tasks;

namespace ExpensePlanner.Services
{
    // Minimal Smtp sender that implements the local IEmailSender interface
    // Replace with real SMTP logic if desired.
    public class SmtpEmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string message)
        {
            // TODO: integrate SMTP sending, currently a noop for build
            return Task.CompletedTask;
        }
    }
}
