using System.Threading.Tasks;

namespace ExpensePlanner.Services
{
    public class AutoCategorizerService : IAutoCategorizer
    {
        public Task<string> PredictCategoryAsync(string title, string? note = null)
        {
            // Prosty heurystyczny stub; możesz podmienić na model ML / API
            if (string.IsNullOrWhiteSpace(title))
                return Task.FromResult("Inne");

            var t = title.ToLowerInvariant();
            var n = note?.ToLowerInvariant() ?? "";

            if (t.Contains("uber") || t.Contains("taxi") || t.Contains("bolt")) return Task.FromResult("Transport");
            if (t.Contains("spotify") || t.Contains("netflix") || n.Contains("subscription")) return Task.FromResult("Rozrywka");
            if (t.Contains("market") || t.Contains("tesco") || t.Contains("aldi") || t.Contains("biedronka")) return Task.FromResult("Zakupy");
            if (t.Contains("rent") || t.Contains("czynsz") || n.Contains("mieszkanie")) return Task.FromResult("Mieszkanie");
            if (t.Contains("gas") || t.Contains("petrol") || t.Contains("bp")) return Task.FromResult("Paliwo");
            return Task.FromResult("Inne");
        }
    }
}
