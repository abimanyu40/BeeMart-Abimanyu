using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Pages.Transaction
{
    public class HistoryModel : PageModel
    {
        public string UserId { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        public IActionResult OnGet()
        {
            Username = HttpContext.Session.GetString("Username") ?? string.Empty;
            UserId = HttpContext.Session.GetString("UserId") ?? string.Empty;
            Role = HttpContext.Session.GetString("Role") ?? string.Empty;

            if (string.IsNullOrEmpty(Username))
            {
                return RedirectToPage("/Auth/Login");
            }

            return Page();
        }
    }
}
