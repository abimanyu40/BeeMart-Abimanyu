using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IHttpClientFactory _clientFactory;

        public IndexModel(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        public string UserId { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string InvoiceNo { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync()
        {
            Username = HttpContext.Session.GetString("Username") ?? string.Empty;
            UserId = HttpContext.Session.GetString("UserId") ?? string.Empty;
            Role = HttpContext.Session.GetString("Role") ?? string.Empty;

            // If not logged in, redirect to Login
            if (string.IsNullOrEmpty(Username))
            {
                return RedirectToPage("/Auth/Login");
            }

            // Fetch next invoice number
            try
            {
                var client = _clientFactory.CreateClient("BackendApi");
                var invoiceResult = await client.GetFromJsonAsync<InvoiceResponse>($"/api/v1/transactions/next-invoice?userId={UserId}");
                InvoiceNo = invoiceResult?.InvoiceNo ?? $"{UserId}{System.DateTime.Now:ddMMyy}001";
            }
            catch
            {
                InvoiceNo = $"{UserId}{System.DateTime.Now:ddMMyy}001";
            }

            return Page();
        }

        public class InvoiceResponse
        {
            public string InvoiceNo { get; set; } = string.Empty;
        }
    }
}
