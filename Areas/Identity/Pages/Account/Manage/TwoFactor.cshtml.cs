using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ExpensePlanner.Models;
using QRCoder;
using System;
using System.Text;
using System.Threading.Tasks;

namespace ExpensePlanner.Areas.Identity.Pages.Account.Manage
{
    public partial class TwoFactorModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public TwoFactorModel(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public string? QrCodeImageUrl { get; set; }
        public string? SharedKey { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var key = await _userManager.GetAuthenticatorKeyAsync(user);
            if (string.IsNullOrEmpty(key))
            {
                await _userManager.ResetAuthenticatorKeyAsync(user);
                key = await _userManager.GetAuthenticatorKeyAsync(user);
            }

            SharedKey = FormatKey(key);
            QrCodeImageUrl = GenerateQrCodeUri(user.Email ?? "user@example.com", key);
            return Page();
        }

        private string FormatKey(string? unformattedKey)
        {
            if (string.IsNullOrEmpty(unformattedKey))
                throw new ArgumentException("Key cannot be null or empty.", nameof(unformattedKey));

            var result = new StringBuilder();
            for (int i = 0; i < unformattedKey.Length; i++)
            {
                if (i > 0 && i % 4 == 0) result.Append(' ');
                result.Append(unformattedKey[i]);
            }
            return result.ToString().ToLowerInvariant();
        }

        private string GenerateQrCodeUri(string email, string? unformattedKey)
        {
            if (string.IsNullOrEmpty(unformattedKey))
                throw new ArgumentException("Key cannot be null or empty.", nameof(unformattedKey));

            var issuer = "ExpensePlanner";
            var uri = $"otpauth://totp/{Uri.EscapeDataString(issuer)}:{Uri.EscapeDataString(email)}?secret={unformattedKey}&issuer={Uri.EscapeDataString(issuer)}&digits=6";

            using var qrGenerator = new QRCodeGenerator();
            using var qrData = qrGenerator.CreateQrCode(uri, QRCodeGenerator.ECCLevel.Q);
            var png = new PngByteQRCode(qrData);
            var bytes = png.GetGraphic(20);
            return $"data:image/png;base64,{Convert.ToBase64String(bytes)}";
        }
    }
}
