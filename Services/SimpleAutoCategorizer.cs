using System.Threading.Tasks;

namespace ExpensePlanner.Services
{
    // Prosta heurystyka kategoryzująca
    public class SimpleAutoCategorizer : IAutoCategorizer
    {
        public Task<string> PredictCategoryAsync(string title, string? note = null)
        {
            if (string.IsNullOrWhiteSpace(title)) return Task.FromResult("Inne");
            var text = (title + " " + (note ?? "")).ToLowerInvariant();

            if (text.Contains("uber") || text.Contains("taxi") || text.Contains("bolt")) return Task.FromResult("Transport");
            if (text.Contains("spotify") || text.Contains("netflix") || text.Contains("prime")) return Task.FromResult("Rozrywka");
            if (text.Contains("market") || text.Contains("tesco") || text.Contains("aldi") || text.Contains("lidl")) return Task.FromResult("Zakupy");
            if (text.Contains("rent") || text.Contains("czynsz") || text.Contains("mieszkanie")) return Task.FromResult("Mieszkanie");
            if (text.Contains("gas") || text.Contains("paliw") || text.Contains("petrol")) return Task.FromResult("Paliwo");
            if (text.Contains("salary") || text.Contains("wynagrodzenie") || text.Contains("pensja")) return Task.FromResult("Przychód");
            return Task.FromResult("Inne");
        }
    }
}
