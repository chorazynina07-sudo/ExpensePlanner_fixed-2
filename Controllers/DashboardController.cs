using ExpensePlanner.Data;
using ExpensePlanner.Services;
using ExpensePlanner.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ExpensePlanner.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IReportService _reportService;

        public DashboardController(ApplicationDbContext db, IReportService reportService)
        {
            _db = db;
            _reportService = reportService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new InvalidOperationException("User ID cannot be null.");
            
            var user = await _db.Users.FindAsync(userId);
            if (user == null)
            {
                Console.WriteLine("[ERROR] User not found for ID: " + userId);
                return NotFound();
            }

            var recentExpenses = _db.Expenses
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.TransactionDate)
                .Take(5)
                .Select(e => new DashboardViewModel.ExpenseItem
                {
                    Title = e.Title,
                    Amount = e.Price,
                    Date = e.TransactionDate
                })
                .ToList();

            var viewModel = new DashboardViewModel
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                AvatarUrl = user.AvatarUrl,
                Email = user.Email,
                CreatedAt = DateTime.UtcNow, // ApplicationUser no longer stores CreatedAt; show current time or other fallback
                MonthlyBudget = user.MonthlyBudget,
                SpentThisMonth = await _reportService.GetMonthlyTotalAsync(userId),
                RecentExpenses = recentExpenses
            };

            return View(viewModel);
        }
    }
}
