using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using ExpensePlanner.Models;
using ExpensePlanner.Services;
using Microsoft.AspNetCore.Identity.UI.Services;
using System.Security.Claims;
using System;

namespace ExpensePlanner.Services.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _reportService;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReportsController(IReportService reportService, UserManager<ApplicationUser> userManager)
        {
            _reportService = reportService;
            _userManager = userManager;
        }

        // GET api/reports/download?year=2025&month=11
        [HttpGet("download")]
        public async Task<IActionResult> Download(int? year, int? month)
        {
            var y = year ?? DateTime.UtcNow.Year;
            var m = month ?? DateTime.UtcNow.Month;
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            var reportBytes = await _reportService.GenerateMonthlyReportAsync(userId, y, m); // returns byte[]
            var fileName = $"report_{y}_{m}.json";
            return File(reportBytes, "application/json", fileName);
        }
    }
}
