using System.Threading.Tasks;

namespace ExpensePlanner.Services
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string email, string subject, string message);
    }
}
