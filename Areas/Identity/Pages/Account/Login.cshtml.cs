using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ExpensePlanner.Models;

namespace ExpensePlanner.Areas.Identity.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public LoginModel(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new InputModel();

        public string? ReturnUrl { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;

            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; } = string.Empty;
        }

        public void OnGet(string? returnUrl = null)
        {
            ReturnUrl = returnUrl ?? Url.Content("~/");
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            ReturnUrl = returnUrl ?? Url.Content("~/");

            if (!ModelState.IsValid)
                return Page();

            // First try the standard password sign-in (works when username == email)
            var pwdResult = await _signInManager.PasswordSignInAsync(Input.Email, Input.Password, isPersistent: false, lockoutOnFailure: false);
            if (pwdResult.Succeeded)
            {
                Console.WriteLine("[INFO] PasswordSignInAsync succeeded for: " + Input.Email);
                return LocalRedirect(returnUrl ?? Url.Content("~/Dashboard"));
            }

            // If PasswordSignInAsync failed, attempt explicit lookup by email then username for diagnostics
            var userByEmail = await _userManager.FindByEmailAsync(Input.Email);
            ApplicationUser? user = userByEmail;
            if (user == null)
            {
                // maybe the user typed username instead of email; try FindByNameAsync
                user = await _userManager.FindByNameAsync(Input.Email);
            }

            if (user == null)
            {
                Console.WriteLine("[WARN] Login failed - user not found for: " + Input.Email);
                ModelState.AddModelError(string.Empty, "Nieprawidłowa próba logowania.");
                return Page();
            }

            // Optional: check email confirmation if your app requires it
            if (_userManager.Options.SignIn.RequireConfirmedAccount && !await _userManager.IsEmailConfirmedAsync(user))
            {
                Console.WriteLine("[WARN] Login failed - email not confirmed for: " + user.Email);
                ModelState.AddModelError(string.Empty, "Konto nie zostało potwierdzone. Sprawdź e-mail.");
                return Page();
            }

            // Check the password explicitly to get clear result and avoid Username/Email mismatches
            var check = await _signInManager.CheckPasswordSignInAsync(user, Input.Password, lockoutOnFailure: false);
            if (check.Succeeded)
            {
                await _signInManager.SignInAsync(user, isPersistent: false);
                Console.WriteLine("[INFO] CheckPasswordSignInAsync succeeded for: " + user.Email);
                return LocalRedirect(returnUrl ?? Url.Content("~/Dashboard"));
            }

            Console.WriteLine("[WARN] Login failed - invalid password for user: " + user.Email);
            ModelState.AddModelError(string.Empty, "Nieprawidłowa próba logowania.");
            return Page();
        }
    }
}
