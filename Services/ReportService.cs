using ExpensePlanner.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Text.Json;

namespace ExpensePlanner.Services
{
    public class ReportService : IReportService
    {
        private readonly ApplicationDbContext _db;
        public ReportService(ApplicationDbContext db) => _db = db;

        public async Task<decimal> GetMonthlyTotalAsync(string userId, int year, int month)
        {
            if (string.IsNullOrEmpty(userId))
                throw new ArgumentException("User ID cannot be null or empty.", nameof(userId));

            var start = new DateTime(year, month, 1);
            var end = start.AddMonths(1);

            // Load prices (no DB column IsExpense) and compute signed sum in memory.
            var prices = await _db.Expenses
                .Where(e => e.UserId == userId && e.CreatedAt >= start && e.CreatedAt < end)
                .Select(e => e.Price)
                .ToListAsync();

            // Convention: positive Price => expense, negative => income
            return prices.Sum(p => p >= 0 ? p : -p * -1); // same as Sum(p => p)
            // simpler:
            // return prices.Sum();
        }

        // backward compatible overload: use current year
        public Task<decimal> GetMonthlyTotalAsync(string userId, int month)
        {
            if (string.IsNullOrEmpty(userId))
                throw new ArgumentException("User ID cannot be null or empty.", nameof(userId));

            return GetMonthlyTotalAsync(userId, DateTime.UtcNow.Year, month);
        }

        // new overload: use current year & current month
        public Task<decimal> GetMonthlyTotalAsync(string userId)
        {
            if (string.IsNullOrEmpty(userId))
                throw new ArgumentException("User ID cannot be null or empty.", nameof(userId));

            return GetMonthlyTotalAsync(userId, DateTime.UtcNow.Year, DateTime.UtcNow.Month);
        }

        public async Task<Dictionary<string, decimal>> GetMonthlyCategorySummaryAsync(string userId, int year, int month)
        {
            if (string.IsNullOrEmpty(userId))
                throw new ArgumentException("User ID cannot be null or empty.", nameof(userId));

            var start = new DateTime(year, month, 1);
            var end = start.AddMonths(1);

            // Load matching expenses to client and then group/sum in-memory.
            var items = await _db.Expenses
                .Where(e => e.UserId == userId && e.CreatedAt >= start && e.CreatedAt < end)
                .Select(e => new { Category = e.Category ?? "Inne", Amount = e.Price })
                .ToListAsync();

            // Treat positive values as expenses, negative as incomes (subtract)
            return items
                .GroupBy(x => x.Category)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Amount)); // positive/negative already encoded in Price
        }

        // backward compatible overload: use current year
        public Task<Dictionary<string, decimal>> GetMonthlyCategorySummaryAsync(string userId, int month)
        {
            if (string.IsNullOrEmpty(userId))
                throw new ArgumentException("User ID cannot be null or empty.", nameof(userId));

            return GetMonthlyCategorySummaryAsync(userId, DateTime.UtcNow.Year, month);
        }

        // new overload: use current year & current month
        public Task<Dictionary<string, decimal>> GetMonthlyCategorySummaryAsync(string userId)
        {
            if (string.IsNullOrEmpty(userId))
                throw new ArgumentException("User ID cannot be null or empty.", nameof(userId));

            return GetMonthlyCategorySummaryAsync(userId, DateTime.UtcNow.Year, DateTime.UtcNow.Month);
        }

        // Generate a simple byte[] report (JSON bytes placeholder). Replace with PDF/Excel generator as needed.
        public async Task<byte[]> GenerateMonthlyReportAsync(string userId, int year, int month)
        {
            if (string.IsNullOrEmpty(userId))
                throw new ArgumentException("User ID cannot be null or empty.", nameof(userId));

            var total = await GetMonthlyTotalAsync(userId, year, month);
            var categories = await GetMonthlyCategorySummaryAsync(userId, year, month);
            var payload = new
            {
                Year = year,
                Month = month,
                Total = total,
                Categories = categories
            };
            var json = JsonSerializer.Serialize(payload);
            return System.Text.Encoding.UTF8.GetBytes(json);
        }
    }
}
