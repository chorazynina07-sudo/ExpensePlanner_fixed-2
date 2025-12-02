using System.Threading.Tasks;

namespace ExpensePlanner.Services
{
    public interface ISmsSender
    {
        Task SendSmsAsync(string number, string message);
    }
}
