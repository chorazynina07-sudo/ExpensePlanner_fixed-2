using ExpensePlanner.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.IO;
using System.Threading.Tasks;

namespace ExpensePlanner.Areas.Identity.Pages.Account.Manage
{
    public class ProfileModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env; // new

        public ProfileModel(UserManager<ApplicationUser> userManager, IWebHostEnvironment env)
        {
            _userManager = userManager;
            _env = env;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new InputModel(); // Ensure Input is initialized

        // Bind the uploaded file directly on the PageModel for reliable binding
        [BindProperty]
        public IFormFile? AvatarImage { get; set; }

        public string AvatarUrl { get; set; } = string.Empty; // Ensure AvatarUrl is not null

        public class InputModel
        {
            public string FirstName { get; set; } = string.Empty; // Ensure not null
            public string LastName { get; set; } = string.Empty; // Ensure not null
            public DateTime? BirthDate { get; set; }
            public string AvatarUrl { get; set; } = string.Empty; // Ensure not null
            public decimal MonthlyBudget { get; set; }
        }

        public async Task<IActionResult> OnGet()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            Input = new InputModel
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                BirthDate = user.BirthDate,
                AvatarUrl = user.AvatarUrl,
                MonthlyBudget = user.MonthlyBudget
            };

            AvatarUrl = user.AvatarUrl;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            // Handle avatar upload if provided
            if (AvatarImage != null && AvatarImage.Length > 0)
            {
                // ensure images/avatars exists under wwwroot
                var uploadsDir = Path.Combine(_env.WebRootPath ?? "wwwroot", "images", "avatars");
                Directory.CreateDirectory(uploadsDir);

                var ext = Path.GetExtension(AvatarImage.FileName);
                var fileName = $"{user.Id}_{DateTime.UtcNow:yyyyMMddHHmmss}{ext}";
                var filePath = Path.Combine(uploadsDir, fileName);

                // save file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await AvatarImage.CopyToAsync(stream);
                }

                // delete previous avatar if it was stored in our folder
                try
                {
                    if (!string.IsNullOrEmpty(user.AvatarUrl) && user.AvatarUrl.StartsWith("/images/avatars/", StringComparison.OrdinalIgnoreCase))
                    {
                        var prev = user.AvatarUrl.Replace("/", Path.DirectorySeparatorChar.ToString()).TrimStart(Path.DirectorySeparatorChar);
                        var prevPath = Path.Combine(_env.WebRootPath ?? "wwwroot", prev);
                        if (System.IO.File.Exists(prevPath))
                        {
                            System.IO.File.Delete(prevPath);
                        }
                    }
                }
                catch
                {
                    // ignore deletion errors
                }

                // update avatar url
                user.AvatarUrl = $"/images/avatars/{fileName}";
            }

            // Update other profile fields
            user.FirstName = Input.FirstName;
            user.LastName = Input.LastName;
            user.BirthDate = Input.BirthDate;
            user.AvatarUrl = user.AvatarUrl ?? Input.AvatarUrl ?? string.Empty;
            user.MonthlyBudget = Input.MonthlyBudget;

            await _userManager.UpdateAsync(user);

            return RedirectToPage();
        }
    }
}
