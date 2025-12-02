using System.Threading.Tasks;

namespace ExpensePlanner.Services
{
    public interface IAutoCategorizer
    {
        Task<string> PredictCategoryAsync(string title, string? note = null);
    }
}
