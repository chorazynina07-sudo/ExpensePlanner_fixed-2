namespace ExpensePlanner
{
	// Minimal templates used by Identity pages. Keep safe defaults.
	public static class EmailTemplates
	{
		public static string ConfirmEmail(string link) => $"Please confirm your account by clicking this link: {link ?? string.Empty}";

		public static string ForgotPassword(string link) => $"Reset your password by clicking this link: {link ?? string.Empty}";

		// Alias kept for pages that call ResetPassword
		public static string ResetPassword(string link) => ForgotPassword(link);
	}
}
