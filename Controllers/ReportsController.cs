using ExpensePlanner.Services;
using ExpensePlanner.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System;

namespace ExpensePlanner.Controllers
{
    [Authorize]
    public class ReportsController : Controller
    {
        private readonly IReportService _reports;

        public ReportsController(IReportService reports)
        {
            _reports = reports;
        }

        // Handle /Reports -> redirect to Monthly for current year/month
        public IActionResult Index()
        {
            var y = DateTime.UtcNow.Year;
            var m = DateTime.UtcNow.Month;
            return RedirectToAction(nameof(Monthly), new { year = y, month = m });
        }

        // GET: /Reports/Monthly?year=2025&month=11
        public async Task<IActionResult> Monthly(int? year, int? month)
        {
            var y = year ?? DateTime.UtcNow.Year;
            var m = month ?? DateTime.UtcNow.Month;
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            var total = await _reports.GetMonthlyTotalAsync(userId, y, m);
            var categories = await _reports.GetMonthlyCategorySummaryAsync(userId, y, m);

            var model = new ReportsMonthlyViewModel
            {
                Year = y,
                Month = m,
                Total = total,
                Categories = categories ?? new System.Collections.Generic.Dictionary<string, decimal>()
            };

            return View(model);
        }
    }
}
