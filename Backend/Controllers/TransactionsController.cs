using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly BeeMartDbContext _context;

        public TransactionsController(BeeMartDbContext context)
        {
            _context = context;
        }

        [HttpGet("next-invoice")]
        public async Task<ActionResult<object>> GetNextInvoice([FromQuery] string? userId)
        {
            var formattedUserId = string.IsNullOrWhiteSpace(userId) ? "00001" : userId.Trim().PadLeft(5, '0');
            if (formattedUserId.Length > 5) formattedUserId = formattedUserId.Substring(0, 5);

            var invoiceNo = await GenerateInvoiceNumber(formattedUserId);
            return Ok(new { invoiceNo });
        }

        private async Task<string> GenerateInvoiceNumber(string userId)
        {
            var dateStr = DateTime.Now.ToString("ddMMyy");
            var prefix = $"{userId}{dateStr}";

            // Find transactions starting with this prefix to get latest running number
            var existingInvoices = await _context.TrTransactions
                .Where(t => t.InvoiceNo.StartsWith(prefix))
                .Select(t => t.InvoiceNo)
                .ToListAsync();

            int nextRunningNo = 1;
            if (existingInvoices.Any())
            {
                var maxNo = 0;
                foreach (var inv in existingInvoices)
                {
                    if (inv.Length >= prefix.Length + 3 &&
                        int.TryParse(inv.Substring(prefix.Length, 3), out int num))
                    {
                        if (num > maxNo) maxNo = num;
                    }
                }
                nextRunningNo = maxNo + 1;
            }

            return $"{prefix}{nextRunningNo:D3}";
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTransactionRequest request)
        {
            if (request.Items == null || !request.Items.Any())
            {
                return BadRequest(new CreateTransactionResponse
                {
                    Success = false,
                    Message = "Keranjang belanja kosong."
                });
            }

            var userId = string.IsNullOrWhiteSpace(request.IdUser) ? "00001" : request.IdUser.Trim().PadLeft(5, '0');
            if (userId.Length > 5) userId = userId.Substring(0, 5);

            // Validate user
            var user = await _context.MsUsers.FirstOrDefaultAsync(u => u.IdUser == userId && u.Stsrc);
            if (user == null)
            {
                return BadRequest(new CreateTransactionResponse
                {
                    Success = false,
                    Message = "Data kasir tidak valid."
                });
            }

            // Validate payment method
            var paymentMethod = await _context.LtPaymentMethods
                .FirstOrDefaultAsync(p => p.IdPaymentMethod == request.IdPaymentMethod && p.Stsrc);
            if (paymentMethod == null)
            {
                return BadRequest(new CreateTransactionResponse
                {
                    Success = false,
                    Message = "Metode pembayaran tidak valid."
                });
            }

            // Validate stock and prepare details
            var productIds = request.Items.Select(i => i.IdProduct).Distinct().ToList();
            var products = await _context.MsProducts
                .Where(p => productIds.Contains(p.IdProduct) && p.Stsrc)
                .ToDictionaryAsync(p => p.IdProduct);

            decimal grandTotal = 0;
            var details = new List<TrTransactionDetail>();
            var newTrId = Guid.NewGuid().ToString();

            foreach (var item in request.Items)
            {
                if (!products.TryGetValue(item.IdProduct, out var product))
                {
                    return BadRequest(new CreateTransactionResponse
                    {
                        Success = false,
                        Message = "Barang tidak ditemukan di katalog."
                    });
                }

                // Check stock
                if (item.Qty > product.Stock)
                {
                    return BadRequest(new CreateTransactionResponse
                    {
                        Success = false,
                        Message = "Jumlah barang yang dimasukkan melebihi sisa stok."
                    });
                }

                // Deduct stock
                product.Stock -= item.Qty;

                var price = product.Price;
                var discount = product.Discount;
                var discountedPrice = price * (1 - (discount / 100m));
                var subtotal = discountedPrice * item.Qty;

                grandTotal += subtotal;

                details.Add(new TrTransactionDetail
                {
                    IdTransactionDetail = Guid.NewGuid().ToString(),
                    IdTransaction = newTrId,
                    IdProduct = product.IdProduct,
                    Qty = item.Qty,
                    Price = price,
                    Discount = discount,
                    SubTotal = subtotal,
                    Stsrc = true,
                    Datein = DateTime.UtcNow,
                    Userin = user.Username
                });
            }

            var invoiceNo = await GenerateInvoiceNumber(userId);

            var transaction = new TrTransaction
            {
                IdTransaction = newTrId,
                InvoiceNo = invoiceNo,
                TransactionDate = DateTime.Now,
                IdUser = userId,
                IdPaymentMethod = request.IdPaymentMethod,
                TotalPrice = grandTotal,
                Stsrc = true,
                Datein = DateTime.UtcNow,
                Userin = user.Username,
                Details = details
            };

            _context.TrTransactions.Add(transaction);
            await _context.SaveChangesAsync();

            // Next invoice number
            var nextInvoiceNo = await GenerateInvoiceNumber(userId);

            return Ok(new CreateTransactionResponse
            {
                Success = true,
                Message = "Transaksi berhasil disimpan!",
                InvoiceNo = invoiceNo,
                NextInvoiceNo = nextInvoiceNo
            });
        }

        [HttpGet("history")]
        public async Task<ActionResult<PagedResult<TransactionHistoryItemDto>>> GetHistory(
            [FromQuery] string? date,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? userId = null,
            [FromQuery] string? role = null)
        {
            if (string.IsNullOrWhiteSpace(date))
            {
                return BadRequest("Tanggal transaksi wajib dipilih.");
            }

            if (!DateTime.TryParse(date, out var targetDate))
            {
                return BadRequest("Format tanggal tidak valid. Gunakan YYYY-MM-DD.");
            }

            if (page < 1) page = 1;
            if (pageSize > 20 || pageSize < 1) pageSize = 20;

            var startDate = targetDate.Date;
            var endDate = startDate.AddDays(1);

            var query = _context.TrTransactions
                .Include(t => t.User)
                .Include(t => t.PaymentMethod)
                .Include(t => t.Details)
                .Where(t => t.Stsrc && t.TransactionDate >= startDate && t.TransactionDate < endDate);

            // Role-based filtering:
            // "Kasir hanya melihat data transaksinya sendiri, sementara Admin dapat melihat data seluruh Kasir."
            var isAdmin = !string.IsNullOrEmpty(role) && role.Equals("Admin", StringComparison.OrdinalIgnoreCase);
            if (!isAdmin)
            {
                if (!string.IsNullOrWhiteSpace(userId))
                {
                    query = query.Where(t => t.IdUser == userId);
                }
            }

            // Order By Ascending based on TransactionDate
            query = query.OrderBy(t => t.TransactionDate);

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new TransactionHistoryItemDto
                {
                    InvoiceNo = t.InvoiceNo,
                    TransactionDate = t.TransactionDate,
                    Cashier = t.User != null ? t.User.FullName : t.IdUser,
                    JmlItem = t.Details.Sum(d => d.Qty),
                    Pembayaran = t.PaymentMethod != null ? t.PaymentMethod.MethodName : "-",
                    TotalPrice = t.TotalPrice
                })
                .ToListAsync();

            return Ok(new PagedResult<TransactionHistoryItemDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            });
        }
    }
}
