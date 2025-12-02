using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ExpensePlanner.Areas.Identity.Pages.Account
{
    public class RegisterConfirmationModel : PageModel
    {
        public string Email { get; set; } = string.Empty; // Ensure Email is not null
        public void OnGet(string email)
        {
            Email = email;
        }
    }
}
