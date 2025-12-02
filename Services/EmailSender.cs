using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace ExpensePlanner.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly string _smtpHost = "smtp.example.com"; // Replace with your SMTP server
        private readonly int _smtpPort = 587; // Replace with your SMTP port (e.g., 465 for SSL, 587 for TLS)
        private readonly string _smtpUser = "your-email@example.com"; // Replace with your SMTP username
        private readonly string _smtpPass = "your-password"; // Replace with your SMTP password

        public async Task SendEmailAsync(string email, string subject, string message)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be null or empty.", nameof(email));

            if (string.IsNullOrWhiteSpace(subject))
                throw new ArgumentException("Subject cannot be null or empty.", nameof(subject));

            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException("Message cannot be null or empty.", nameof(message));

            try
            {
                using var smtpClient = new SmtpClient(_smtpHost)
                {
                    Port = _smtpPort,
                    Credentials = new NetworkCredential(_smtpUser, _smtpPass),
                    EnableSsl = true
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_smtpUser ?? throw new InvalidOperationException("SMTP user is not configured.")),
                    Subject = subject,
                    Body = message,
                    IsBodyHtml = true
                };
                mailMessage.To.Add(email);

                await smtpClient.SendMailAsync(mailMessage);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Failed to send email to {email}: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                throw;
            }
        }
    }
}
