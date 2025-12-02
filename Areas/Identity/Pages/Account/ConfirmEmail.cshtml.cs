using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ExpensePlanner.Models;
using System.Threading.Tasks;

namespace ExpensePlanner.Areas.Identity.Pages.Account
{
    public class ConfirmEmailModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ConfirmEmailModel(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public bool EmailConfirmed { get; set; }

        public async Task<IActionResult> OnGetAsync(string userId, string code)
        {
            if (userId == null || code == null)
                return Redirect("~/");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound("Nie znaleziono użytkownika.");

            var result = await _userManager.ConfirmEmailAsync(user, code);
            EmailConfirmed = result.Succeeded;

            return Page();
        }
    }
}
