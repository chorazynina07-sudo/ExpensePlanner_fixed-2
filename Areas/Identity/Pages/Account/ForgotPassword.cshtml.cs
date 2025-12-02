using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ExpensePlanner.Models;
using ExpensePlanner.Services;
using IEmailSender = ExpensePlanner.Services.IEmailSender; // alias to avoid ambiguity

namespace ExpensePlanner.Areas.Identity.Pages.Account
{
    public class ForgotPasswordModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailSender _emailSender;

        public ForgotPasswordModel(UserManager<ApplicationUser> userManager, IEmailSender emailSender)
        {
            _userManager = userManager;
            _emailSender = emailSender;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new InputModel(); // Ensure Input is initialized

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var user = await _userManager.FindByEmailAsync(Input.Email);

            if (user == null || !await _userManager.IsEmailConfirmedAsync(user))
            {
                return RedirectToPage("./ForgotPasswordConfirmation");
            }

            var code = await _userManager.GeneratePasswordResetTokenAsync(user);

            var link = Url.Page("/Account/ResetPassword",
                                null,
                                new { code, email = Input.Email },
                                Request.Scheme);

            var html = EmailTemplates.ForgotPassword(link ?? string.Empty);

            await _emailSender.SendEmailAsync(Input.Email, "Resetowanie hasła", html);

            return RedirectToPage("./ForgotPasswordConfirmation");
        }
    }
}
