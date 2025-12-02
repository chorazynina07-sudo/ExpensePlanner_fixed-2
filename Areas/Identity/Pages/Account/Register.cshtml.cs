using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using ExpensePlanner.Models;
using ExpensePlanner.Services; // Ensure this is the correct namespace for IEmailSender
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ExpensePlanner.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailSender _emailSender;
        private readonly UrlEncoder _urlEncoder;

        public RegisterModel(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IEmailSender emailSender,
            UrlEncoder urlEncoder)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
            _urlEncoder = urlEncoder;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new InputModel();

        public string? ReturnUrl { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "Email jest wymagany")]
            [EmailAddress(ErrorMessage = "Nieprawidłowy adres email")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "Imię jest wymagane")]
            public string FirstName { get; set; } = string.Empty;

            [Required(ErrorMessage = "Nazwisko jest wymagane")]
            public string LastName { get; set; } = string.Empty;

            [DataType(DataType.Date)]
            public DateTime? BirthDate { get; set; }

            public string? AvatarUrl { get; set; }

            [Required(ErrorMessage = "Hasło jest wymagane")]
            [StringLength(100, ErrorMessage = "Hasło musi mieć od {2} do {1} znaków.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            public string Password { get; set; } = string.Empty;

            [DataType(DataType.Password)]
            [Compare(nameof(Password), ErrorMessage = "Hasła nie są identyczne.")]
            public string ConfirmPassword { get; set; } = string.Empty;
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

            var user = new ApplicationUser
            {
                UserName = Input.Email,
                Email = Input.Email,
                FirstName = Input.FirstName,
                LastName = Input.LastName,
                BirthDate = Input.BirthDate,
                AvatarUrl = Input.AvatarUrl ?? string.Empty, // Ensure AvatarUrl is not null
                MonthlyBudget = 0
            };

            var result = await _userManager.CreateAsync(user, Input.Password);

            if (result.Succeeded)
            {
                var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);

                var callbackUrl = Url.Page(
                    "/Account/ConfirmEmail",
                    pageHandler: null,
                    values: new { userId = user.Id, code = code },
                    protocol: Request.Scheme);

                var html = ExpensePlanner.EmailTemplates.ConfirmEmail(callbackUrl ?? string.Empty);

                await _emailSender.SendEmailAsync(
                    Input.Email,
                    "Potwierdź swój adres email",
                    html
                );

                // Automatically log in the user after registration
                await _signInManager.SignInAsync(user, isPersistent: false);

                // Redirect to the dashboard
                return LocalRedirect(Url.Content("~/Dashboard"));
            }

            foreach (var err in result.Errors)
            {
                Console.WriteLine($"[ERROR] Registration error: {err.Description}");
                ModelState.AddModelError(string.Empty, err.Description);
            }

            return Page();
        }
    }
}
