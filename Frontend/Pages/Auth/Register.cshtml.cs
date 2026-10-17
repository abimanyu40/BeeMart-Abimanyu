using System.ComponentModel.DataAnnotations;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Pages.Auth
{
    public class RegisterModel : PageModel
    {
        private readonly IHttpClientFactory _clientFactory;

        public RegisterModel(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        [BindProperty]
        [Required(ErrorMessage = "Username wajib diisi.")]
        public string Username { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Full Name wajib diisi.")]
        public string FullName { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Password wajib diisi.")]
        public string Password { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Re-Password wajib diisi.")]
        public string RePassword { get; set; } = string.Empty;

        [BindProperty]
        public string Role { get; set; } = "Cashier";

        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(Username) ||
                string.IsNullOrWhiteSpace(FullName) ||
                string.IsNullOrWhiteSpace(Password) ||
                string.IsNullOrWhiteSpace(RePassword))
            {
                ErrorMessage = "Username, Full Name, Password & Re-Password harus diisi";
                return Page();
            }

            if (Password != RePassword)
            {
                ErrorMessage = "Password dan Re-Password tidak cocok.";
                return Page();
            }

            try
            {
                var client = _clientFactory.CreateClient("BackendApi");
                var response = await client.PostAsJsonAsync("/api/v1/auth/register", new
                {
                    Username = Username.Trim(),
                    FullName = FullName.Trim(),
                    Password = Password,
                    RePassword = RePassword,
                    Role = Role
                });

                var result = await response.Content.ReadFromJsonAsync<RegisterApiResult>();
                if (response.IsSuccessStatusCode && result != null && result.Success)
                {
                    SuccessMessage = "Registrasi akun berhasil! Silakan login.";
                    return Page();
                }

                ErrorMessage = result?.Message ?? "username has already exists";
            }
            catch
            {
                ErrorMessage = "Gagal terhubung ke Backend API. Pastikan server backend berjalan.";
            }

            return Page();
        }

        public class RegisterApiResult
        {
            public bool Success { get; set; }
            public string Message { get; set; } = string.Empty;
        }
    }
}
