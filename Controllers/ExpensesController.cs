using ExpensePlanner.Data;
using ExpensePlanner.Models;
using ExpensePlanner.Services;
using ExpensePlanner.ViewModels; // added
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using System.Security.Claims;
using System.Text.Json;

namespace ExpensePlanner.Controllers
{
    [Authorize]
    public class ExpensesController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IAutoCategorizer _autoCategorizer;
        private readonly ICategoryService _categoryService;

        public ExpensesController(ApplicationDbContext db, IAutoCategorizer autoCategorizer, ICategoryService categoryService)
        {
            _db = db;
            _autoCategorizer = autoCategorizer;
            _categoryService = categoryService;
        }

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // GET: Expenses
        public async Task<IActionResult> Index()
        {
            var userId = CurrentUserId;

            var list = await _db.Expenses
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.CreatedAt)
                .Select(e => new ExpenseViewModel
                {
                    ExpenseId = e.Id,
                    Title = e.Title,
                    // derive IsExpense from Price sign; show signed amount for display
                    IsExpense = e.Price >= 0,
                    Amount = Math.Abs(e.Price != 0m ? e.Price : e.Amount),
                    TransactionDate = e.TransactionDate,
                    Name = e.Name,
                    Category = e.Category,
                    Price = e.Price,
                    CreatedAt = e.CreatedAt,
                    Notes = e.Notes
                })
                .ToListAsync();

            // compute category totals for chart but only for expenses (positive Price)
            var expenseSums = list
                .Where(x => x.IsExpense)
                .GroupBy(x => string.IsNullOrWhiteSpace(x.Category) ? "Inne" : x.Category)
                .Select(g => new { Category = g.Key, Total = g.Sum(x => x.Amount) })
                .OrderByDescending(x => x.Total)
                .ToList();

            ViewBag.ChartLabels = JsonSerializer.Serialize(expenseSums.Select(x => x.Category));
            ViewBag.ChartData = JsonSerializer.Serialize(expenseSums.Select(x => x.Total));

            return View(list);
        }

        // GET: Expenses/Create
        public IActionResult Create()
        {
            // provide categories to the view via ViewBag
            ViewBag.Categories = _categoryService.GetAll();
            // return an empty view-model instead of the entity to match the Create.cshtml model
            return View(new ExpenseViewModel
            {
                TransactionDate = DateTime.UtcNow,
                Amount = 0m,
                Price = 0m,
                Name = string.Empty,
                Category = string.Empty,
                Notes = string.Empty,
                IsExpense = true
            });
        }

        // POST: Expenses/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ExpenseViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = _categoryService.GetAll();
                return View(model);
            }

            // choose numeric value
            var rawValue = model.Price != 0m ? model.Price : model.Amount;
            var signedValue = model.IsExpense ? Math.Abs(rawValue) : -Math.Abs(rawValue);

            // map VM -> entity
            var expense = new Expense
            {
                Title = model.Title,
                TransactionDate = model.TransactionDate,
                Name = model.Name,
                Notes = model.Notes,
                Category = string.IsNullOrWhiteSpace(model.Category) ? await _autoCategorizer.PredictCategoryAsync(model.Title, model.Notes) : model.Category,
                Price = signedValue,
                Amount = Math.Abs(signedValue),
                CreatedAt = DateTime.UtcNow,
                UserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new InvalidOperationException("User ID cannot be null.")
            };

            _db.Add(expense);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // helper: map Expense -> ExpenseViewModel
        private static ExpenseViewModel MapToViewModel(Expense e) => new ExpenseViewModel
        {
            ExpenseId = e.Id,
            Title = e.Title,
            // derive displayed amount from stored Price sign (Price may be negative for income)
            Amount = Math.Abs(e.Price != 0m ? e.Price : e.Amount),
            TransactionDate = e.TransactionDate,
            Name = e.Name,
            Category = e.Category,
            Price = e.Price,
            CreatedAt = e.CreatedAt,
            Notes = e.Notes,
            // derive IsExpense from Price sign (positive => expense, negative => income)
            IsExpense = (e.Price >= 0m)
        };

        // GET: Expenses/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var expense = await _db.Expenses.FindAsync(id);
            if (expense == null || expense.UserId != CurrentUserId) return NotFound();

            // provide categories for the edit view
            ViewBag.Categories = _categoryService.GetAll();

            // return viewmodel (view should be strongly-typed to ExpenseViewModel)
            var vm = MapToViewModel(expense);
            return View(vm);
        }

        // POST: Expenses/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ExpenseViewModel model)
        {
            // Use the ExpenseId from the posted model instead of a separate route id
            var id = model.ExpenseId;

            var expense = await _db.Expenses.FindAsync(id);
            if (expense == null || expense.UserId != CurrentUserId) return NotFound();

            if (!ModelState.IsValid)
            {
                // ensure categories are available when re-displaying the form
                ViewBag.Categories = _categoryService.GetAll();
                return View(model);
            }

            // map back from VM to entity
            expense.Title = model.Title;
            var raw = model.Price != 0m ? model.Price : model.Amount;
            expense.Price = model.IsExpense ? Math.Abs(raw) : -Math.Abs(raw);
            expense.Amount = Math.Abs(expense.Price);

            expense.TransactionDate = model.TransactionDate;
            expense.Notes = model.Notes;
            expense.Category = string.IsNullOrWhiteSpace(model.Category)
                ? await _autoCategorizer.PredictCategoryAsync(model.Title, model.Notes)
                : model.Category;

            _db.Update(expense);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Expenses/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var expense = await _db.Expenses.FindAsync(id);
            if (expense == null || expense.UserId != CurrentUserId) return NotFound();

            // return viewmodel so Delete view expecting VM works
            var vm = MapToViewModel(expense);
            return View(vm);
        }

        // POST: Expenses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var expense = await _db.Expenses.FindAsync(id);
            if (expense == null || expense.UserId != CurrentUserId) return NotFound();

            _db.Expenses.Remove(expense);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
