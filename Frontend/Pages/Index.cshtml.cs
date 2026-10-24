using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IHttpClientFactory _clientFactory;
        public IndexModel(IHttpClientFactory clientFactory) => _clientFactory = clientFactory;

        public string UserId { get; set; } = string.Empty;
        public string InvoiceNo { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Username")))
                return RedirectToPage("/Auth/Login");

            UserId = HttpContext.Session.GetString("UserId") ?? string.Empty;

            try
            {
                var client = _clientFactory.CreateClient("BackendApi");
                var invoiceResult = await client.GetFromJsonAsync<InvoiceResponse>($"/api/v1/transactions/next-invoice?userId={UserId}");
                InvoiceNo = invoiceResult?.InvoiceNo ?? $"{UserId}{DateTime.Now:ddMMyy}001";
            }
            catch
            {
                InvoiceNo = $"{UserId}{DateTime.Now:ddMMyy}001";
            }

            return Page();
        }

        public class InvoiceResponse
        {
            public string InvoiceNo { get; set; } = string.Empty;
        }
    }
}
