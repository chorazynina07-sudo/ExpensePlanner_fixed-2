using Microsoft.AspNetCore.Mvc;

namespace ExpensePlanner.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => RedirectToAction("Index", "Expenses");
        public IActionResult Privacy() => View();
    }
}
