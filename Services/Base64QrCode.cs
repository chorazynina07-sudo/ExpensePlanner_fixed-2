using System;

namespace ExpensePlanner.Models
{
    // Prosty typ zastępczy — TwoFactor page może oczekiwać takiego obiektu.
    public class Base64QrCode
    {
        public string ImageUrl { get; set; } = string.Empty;

        public Base64QrCode() { }

        public Base64QrCode(string base64Image)
        {
            ImageUrl = base64Image;
        }

        public override string ToString() => ImageUrl;
    }
}
