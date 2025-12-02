using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ExpensePlanner.Areas.Identity.Pages.Account.Manage
{
	[Microsoft.AspNetCore.Authorization.Authorize]
	public class IndexModel : PageModel
	{
		public IActionResult OnGet()
		{
			// Redirect to the Profile page in the same folder (Manage/Profile)
			return RedirectToPage("./Profile");
		}
	}
}
