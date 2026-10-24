using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AuthController(BeeMartDbContext db) : ControllerBase
    {
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password))
                return BadRequest(new { success = false, message = "Username dan Password wajib diisi." });

            var user = await db.MsUsers.FirstOrDefaultAsync(u => u.Username.ToLower() == req.Username.Trim().ToLower() && u.Stsrc);
            var expectedRole = req.Role.Equals("Kasir", StringComparison.OrdinalIgnoreCase) ? "Cashier" : req.Role;

            if (user == null ||
                (!user.Role.Equals(expectedRole, StringComparison.OrdinalIgnoreCase) && !user.Role.Equals(req.Role, StringComparison.OrdinalIgnoreCase)) ||
                !SimpleHash.Verify(req.Password, user.PasswordHash))
            {
                return BadRequest(new { success = false, message = "Invalid login" });
            }

            return Ok(new
            {
                success = true,
                user = new { idUser = user.IdUser, username = user.Username, role = user.Role }
            });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.FullName) ||
                string.IsNullOrWhiteSpace(req.Password) || string.IsNullOrWhiteSpace(req.RePassword))
                return BadRequest(new { success = false, message = "Semua field wajib diisi." });

            if (req.Password != req.RePassword)
                return BadRequest(new { success = false, message = "Password dan Re-Password tidak cocok." });

            if (await db.MsUsers.AnyAsync(u => u.Username.ToLower() == req.Username.Trim().ToLower()))
                return BadRequest(new { success = false, message = "username has already exists" });

            var rand = new Random();
            string newIdUser;
            do { newIdUser = rand.Next(10000, 99999).ToString(); }
            while (await db.MsUsers.AnyAsync(u => u.IdUser == newIdUser));

            db.MsUsers.Add(new MsUser
            {
                IdUser = newIdUser,
                Username = req.Username.Trim(),
                FullName = req.FullName.Trim(),
                PasswordHash = SimpleHash.Sha256(req.Password),
                Role = req.Role.Equals("Kasir", StringComparison.OrdinalIgnoreCase) ? "Cashier" : req.Role
            });
            await db.SaveChangesAsync();

            return Ok(new { success = true, message = "Registrasi akun berhasil." });
        }
    }

    [ApiController]
    [Route("api/v1/[controller]")]
    public class ProductsController(BeeMartDbContext db) : ControllerBase
    {
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? q)
        {
            if (string.IsNullOrWhiteSpace(q)) return Ok(Array.Empty<object>());

            var keyword = q.Trim().ToLower();
            var products = await db.MsProducts
                .Where(p => p.Stsrc && p.Name.ToLower().Contains(keyword))
                .OrderBy(p => p.Name)
                .Take(10)
                .Select(p => new { p.IdProduct, p.Name, p.Weight, p.Stock, p.Price, p.Discount })
                .ToListAsync();

            return Ok(products);
        }
    }

    [ApiController]
    [Route("api/v1/payment-methods")]
    public class PaymentMethodsController(BeeMartDbContext db) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var methods = await db.LtPaymentMethods
                .Where(m => m.Stsrc)
                .OrderBy(m => m.IdPaymentMethod)
                .Select(m => new { m.IdPaymentMethod, m.MethodName })
                .ToListAsync();

            return Ok(methods);
        }
    }

    [ApiController]
    [Route("api/v1/[controller]")]
    public class TransactionsController(BeeMartDbContext db) : ControllerBase
    {
        private async Task<string> GenerateInvoiceNumber(string userId)
        {
            var uid = userId.Trim().PadLeft(5, '0')[..5];
            var prefix = $"{uid}{DateTime.Now:ddMMyy}";
            var existing = await db.TrTransactions
                .Where(t => t.InvoiceNo.StartsWith(prefix))
                .Select(t => t.InvoiceNo)
                .ToListAsync();

            var maxNo = existing
                .Where(inv => inv.Length >= prefix.Length + 3 && int.TryParse(inv.Substring(prefix.Length, 3), out _))
                .Select(inv => int.Parse(inv.Substring(prefix.Length, 3)))
                .DefaultIfEmpty(0)
                .Max();

            return $"{prefix}{maxNo + 1:D3}";
        }

        [HttpGet("next-invoice")]
        public async Task<IActionResult> GetNextInvoice([FromQuery] string? userId) =>
            Ok(new { invoiceNo = await GenerateInvoiceNumber(userId ?? "00001") });

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTransactionRequest req)
        {
            if (req.Items == null || req.Items.Count == 0)
                return BadRequest(new { success = false, message = "Keranjang belanja kosong." });

            var userId = (req.IdUser ?? "00001").Trim().PadLeft(5, '0')[..5];
            var user = await db.MsUsers.FirstOrDefaultAsync(u => u.IdUser == userId && u.Stsrc);
            if (user == null)
                return BadRequest(new { success = false, message = "Data kasir tidak valid." });

            var payment = await db.LtPaymentMethods.FirstOrDefaultAsync(p => p.IdPaymentMethod == req.IdPaymentMethod && p.Stsrc);
            if (payment == null)
                return BadRequest(new { success = false, message = "Metode pembayaran tidak valid." });

            var pIds = req.Items.Select(i => i.IdProduct).Distinct().ToList();
            var products = await db.MsProducts.Where(p => pIds.Contains(p.IdProduct) && p.Stsrc).ToDictionaryAsync(p => p.IdProduct);

            decimal grandTotal = 0;
            var trId = Guid.NewGuid().ToString();
            var details = new List<TrTransactionDetail>();

            foreach (var item in req.Items)
            {
                if (!products.TryGetValue(item.IdProduct, out var prod))
                    return BadRequest(new { success = false, message = "Barang tidak ditemukan di katalog." });

                if (item.Qty > prod.Stock)
                    return BadRequest(new { success = false, message = "Jumlah barang yang dimasukkan melebihi sisa stok." });

                prod.Stock -= item.Qty;
                var subtotal = prod.Price * (1 - (prod.Discount / 100m)) * item.Qty;
                grandTotal += subtotal;

                details.Add(new TrTransactionDetail
                {
                    IdTransaction = trId,
                    IdProduct = prod.IdProduct,
                    Qty = item.Qty,
                    Price = prod.Price,
                    Discount = prod.Discount,
                    SubTotal = subtotal,
                    Userin = user.Username
                });
            }

            var invoiceNo = await GenerateInvoiceNumber(userId);
            db.TrTransactions.Add(new TrTransaction
            {
                IdTransaction = trId,
                InvoiceNo = invoiceNo,
                TransactionDate = DateTime.Now,
                IdUser = userId,
                IdPaymentMethod = req.IdPaymentMethod,
                TotalPrice = grandTotal,
                Userin = user.Username,
                Details = details
            });

            await db.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Transaksi berhasil disimpan!",
                nextInvoiceNo = await GenerateInvoiceNumber(userId)
            });
        }

        [HttpGet("history")]
        public async Task<IActionResult> GetHistory(
            [FromQuery] string? date,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? userId = null,
            [FromQuery] string? role = null)
        {
            if (string.IsNullOrWhiteSpace(date) || !DateTime.TryParse(date, out var targetDate))
                return BadRequest("Tanggal transaksi wajib dipilih.");

            if (page < 1) page = 1;
            if (pageSize > 20 || pageSize < 1) pageSize = 20;

            var start = targetDate.Date;
            var end = start.AddDays(1);

            var query = db.TrTransactions
                .Include(t => t.User)
                .Include(t => t.PaymentMethod)
                .Include(t => t.Details)
                .Where(t => t.Stsrc && t.TransactionDate >= start && t.TransactionDate < end);

            if (!string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(userId))
                query = query.Where(t => t.IdUser == userId);

            query = query.OrderBy(t => t.TransactionDate);

            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new
                {
                    invoiceNo = t.InvoiceNo,
                    transactionDate = t.TransactionDate,
                    cashier = t.User != null ? t.User.FullName : t.IdUser,
                    jmlItem = t.Details.Sum(d => d.Qty),
                    pembayaran = t.PaymentMethod != null ? t.PaymentMethod.MethodName : "-",
                    totalPrice = t.TotalPrice
                })
                .ToListAsync();

            return Ok(new
            {
                items,
                totalCount,
                page,
                pageSize,
                totalPages = (int)Math.Ceiling((double)totalCount / pageSize)
            });
        }
    }
}
