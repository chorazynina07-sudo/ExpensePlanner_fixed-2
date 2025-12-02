using System.Threading.Tasks;

namespace ExpensePlanner.Services
{
    public interface IAppEmailSender
    {
        Task SendEmailAsync(string to, string subject, string htmlMessage);
    }
}
