namespace ExpensePlanner.Services
{
    public class EmailSettings
    {
        public string Provider { get; set; } = "Smtp";
        public string Host { get; set; } = string.Empty; // Ensure not null
        public int Port { get; set; } = 587;
        public bool EnableSsl { get; set; } = true;
        public string Username { get; set; } = string.Empty; // Ensure not null
        public string Password { get; set; } = string.Empty; // Ensure not null
        public string FromName { get; set; } = "ExpensePlanner";
        public string FromAddress { get; set; } = string.Empty; // Ensure not null
        public string SendGridApiKey { get; set; } = string.Empty; // Ensure not null
        public int RetryCount { get; set; } = 2;
        public int RetryDelayMilliseconds { get; set; } = 500;
    }
}
