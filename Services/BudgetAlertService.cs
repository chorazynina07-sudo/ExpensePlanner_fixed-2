using ExpensePlanner.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace ExpensePlanner.Services
{
    public class BudgetAlertService
    {
        private readonly ApplicationDbContext _context;

        public BudgetAlertService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<decimal> GetTotalExpensesForUser(string userId)
        {
            return await _context.Expenses
                .Where(e => e.UserId == userId)
                .SumAsync(e => e.Amount);
        }

        public Task CheckAndNotifyAsync()
        {
            // TODO: examine budgets, compare to spend and notify users
            return Task.CompletedTask;
        }

        // Overload used by hosted service (accepts userId)
        public Task CheckAndNotifyAsync(string userId)
        {
            // TODO: examine budgets for the specific user and notify
            return Task.CompletedTask;
        }
    }
}
