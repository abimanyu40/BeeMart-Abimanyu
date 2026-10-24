using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Pages.Auth
{
    public class LoginModel : PageModel
    {
        private readonly IHttpClientFactory _clientFactory;
        public LoginModel(IHttpClientFactory clientFactory) => _clientFactory = clientFactory;

        [BindProperty] public string Username { get; set; } = string.Empty;
        [BindProperty] public string Password { get; set; } = string.Empty;
        [BindProperty] public string Role { get; set; } = "Cashier";
        public string? ErrorMessage { get; set; }

        public IActionResult OnGet()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("Username")))
                return RedirectToPage("/Index");
            return Page();
        }

        public IActionResult OnGetLogout()
        {
            HttpContext.Session.Clear();
            return RedirectToPage("/Auth/Login");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Username dan Password wajib diisi.";
                return Page();
            }

            try
            {
                var client = _clientFactory.CreateClient("BackendApi");
                var response = await client.PostAsJsonAsync("/api/v1/auth/login", new
                {
                    Username = Username.Trim(),
                    Password,
                    Role
                });

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<LoginResult>();
                    if (result is { Success: true, User: not null })
                    {
                        HttpContext.Session.SetString("UserId", result.User.IdUser);
                        HttpContext.Session.SetString("Username", result.User.Username);
                        HttpContext.Session.SetString("Role", result.User.Role);
                        return RedirectToPage("/Index");
                    }
                }

                ErrorMessage = "Invalid login";
            }
            catch
            {
                ErrorMessage = "Gagal terhubung ke Backend API.";
            }

            return Page();
        }

        public class LoginResult
        {
            public bool Success { get; set; }
            public UserInfo? User { get; set; }
        }

        public class UserInfo
        {
            public string IdUser { get; set; } = string.Empty;
            public string Username { get; set; } = string.Empty;
            public string Role { get; set; } = string.Empty;
        }
    }
}
