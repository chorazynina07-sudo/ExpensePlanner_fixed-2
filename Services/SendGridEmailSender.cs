using System.Threading.Tasks;

namespace ExpensePlanner.Services
{
    // Minimal local SendGrid sender that implements the local IEmailSender interface
    // Replace with real SendGrid client implementation if desired.
    public class SendGridEmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string message)
        {
            // TODO: integrate SendGrid SDK here. For now, no-op to allow build.
            return Task.CompletedTask;
        }
    }
}
