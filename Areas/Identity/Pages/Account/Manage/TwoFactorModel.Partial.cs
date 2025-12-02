namespace ExpensePlanner.Areas.Identity.Pages.Account.Manage
{
	// Partial to add missing QrCodeImage member referenced by the Razor page.
	public partial class TwoFactorModel
	{
		// simple string property used by the view; fill with actual QR generation code where needed.
		public string QrCodeImage { get; set; } = string.Empty;
	}
}
