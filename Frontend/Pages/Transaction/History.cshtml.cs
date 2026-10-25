using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Pages.Transaction
{
    public class HistoryModel : PageModel
    {
        public string UserId { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        public IActionResult OnGet()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Username")))
                return RedirectToPage("/Auth/Login");

            UserId = HttpContext.Session.GetString("UserId") ?? string.Empty;
            Role = HttpContext.Session.GetString("Role") ?? string.Empty;
            return Page();
        }
    }
}
