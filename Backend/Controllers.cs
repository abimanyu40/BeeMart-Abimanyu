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
    // ==============================================================
    // 1. AUTH CONTROLLER (Login & Registrasi Kasir / Admin)
    // ==============================================================
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly BeeMartDbContext _db;
        public AuthController(BeeMartDbContext db) => _db = db;

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password))
                return BadRequest(new LoginResponse { Success = false, Message = "Username dan Password wajib diisi." });

            var user = await _db.MsUsers.FirstOrDefaultAsync(u => u.Username.ToLower() == req.Username.Trim().ToLower() && u.Stsrc);
            if (user == null)
                return BadRequest(new LoginResponse { Success = false, Message = "Invalid login" });

            // Validasi Role (Kasir / Admin)
            var expectedRole = req.Role.Equals("Kasir", StringComparison.OrdinalIgnoreCase) ? "Cashier" : req.Role;
            if (!user.Role.Equals(expectedRole, StringComparison.OrdinalIgnoreCase) &&
                !user.Role.Equals(req.Role, StringComparison.OrdinalIgnoreCase))
                return BadRequest(new LoginResponse { Success = false, Message = "Invalid login" });

            // Verifikasi Password Hash
            if (!SimpleHash.Verify(req.Password, user.PasswordHash))
                return BadRequest(new LoginResponse { Success = false, Message = "Invalid login" });

            return Ok(new LoginResponse
            {
                Success = true,
                Message = "Login berhasil",
                User = new UserDto { IdUser = user.IdUser, Username = user.Username, FullName = user.FullName, Role = user.Role }
            });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.FullName) ||
                string.IsNullOrWhiteSpace(req.Password) || string.IsNullOrWhiteSpace(req.RePassword))
                return BadRequest(new RegisterResponse { Success = false, Message = "Semua field wajib diisi." });

            if (req.Password != req.RePassword)
                return BadRequest(new RegisterResponse { Success = false, Message = "Password dan Re-Password tidak cocok." });

            if (await _db.MsUsers.AnyAsync(u => u.Username.ToLower() == req.Username.Trim().ToLower()))
                return BadRequest(new RegisterResponse { Success = false, Message = "username has already exists" });

            // Buat IdUser 5-digit unik
            var rand = new Random();
            string newIdUser;
            do { newIdUser = rand.Next(10000, 99999).ToString(); }
            while (await _db.MsUsers.AnyAsync(u => u.IdUser == newIdUser));

            var role = req.Role.Equals("Kasir", StringComparison.OrdinalIgnoreCase) ? "Cashier" : req.Role;
            var newUser = new MsUser
            {
                IdUser = newIdUser,
                Username = req.Username.Trim(),
                FullName = req.FullName.Trim(),
                PasswordHash = SimpleHash.Sha256(req.Password),
                Role = role
            };

            _db.MsUsers.Add(newUser);
            await _db.SaveChangesAsync();

            return Ok(new RegisterResponse
            {
                Success = true,
                Message = "Registrasi akun berhasil.",
                User = new UserDto { IdUser = newUser.IdUser, Username = newUser.Username, FullName = newUser.FullName, Role = newUser.Role }
            });
        }
    }

    // ==============================================================
    // 2. PRODUCTS CONTROLLER (Pencarian Katalog Barang Maksimal 10)
    // ==============================================================
    [ApiController]
    [Route("api/v1/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly BeeMartDbContext _db;
        public ProductsController(BeeMartDbContext db) => _db = db;

        [HttpGet("search")]
        public async Task<ActionResult<List<ProductDto>>> Search([FromQuery] string? q)
        {
            if (string.IsNullOrWhiteSpace(q)) return Ok(new List<ProductDto>());

            var keyword = q.Trim().ToLower();
            // Spesifikasi: Tampilkan maksimal 10 data yang memiliki nama serupa
            var products = await _db.MsProducts
                .Where(p => p.Stsrc && p.Name.ToLower().Contains(keyword))
                .OrderBy(p => p.Name)
                .Take(10)
                .Select(p => new ProductDto
                {
                    IdProduct = p.IdProduct,
                    Name = p.Name,
                    Weight = p.Weight,
                    Stock = p.Stock,
                    Price = p.Price,
                    Discount = p.Discount
                })
                .ToListAsync();

            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetById(string id)
        {
            var p = await _db.MsProducts.FirstOrDefaultAsync(x => x.IdProduct == id && x.Stsrc);
            if (p == null) return NotFound();
            return Ok(new ProductDto { IdProduct = p.IdProduct, Name = p.Name, Weight = p.Weight, Stock = p.Stock, Price = p.Price, Discount = p.Discount });
        }
    }

    // ==============================================================
    // 3. PAYMENT METHODS CONTROLLER (Master Metode Pembayaran)
    // ==============================================================
    [ApiController]
    [Route("api/v1/payment-methods")]
    public class PaymentMethodsController : ControllerBase
    {
        private readonly BeeMartDbContext _db;
        public PaymentMethodsController(BeeMartDbContext db) => _db = db;

        [HttpGet]
        public async Task<ActionResult<List<PaymentMethodDto>>> GetAll()
        {
            var methods = await _db.LtPaymentMethods
                .Where(m => m.Stsrc)
                .OrderBy(m => m.IdPaymentMethod)
                .Select(m => new PaymentMethodDto { IdPaymentMethod = m.IdPaymentMethod, MethodName = m.MethodName })
                .ToListAsync();

            return Ok(methods);
        }
    }

    // ==============================================================
    // 4. TRANSACTIONS CONTROLLER (Invoice, Checkout, & Riwayat)
    // ==============================================================
    [ApiController]
    [Route("api/v1/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly BeeMartDbContext _db;
        public TransactionsController(BeeMartDbContext db) => _db = db;

        // Generator Format: [5 digit IdUser][ddMMyy][3 digit running no]
        private async Task<string> GenerateInvoiceNumber(string userId)
        {
            var formattedUserId = userId.Trim().PadLeft(5, '0');
            if (formattedUserId.Length > 5) formattedUserId = formattedUserId.Substring(0, 5);

            var prefix = $"{formattedUserId}{DateTime.Now:ddMMyy}";
            var existingInvoices = await _db.TrTransactions
                .Where(t => t.InvoiceNo.StartsWith(prefix))
                .Select(t => t.InvoiceNo)
                .ToListAsync();

            int nextNo = 1;
            if (existingInvoices.Any())
            {
                var maxNo = existingInvoices
                    .Where(inv => inv.Length >= prefix.Length + 3 && int.TryParse(inv.Substring(prefix.Length, 3), out _))
                    .Select(inv => int.Parse(inv.Substring(prefix.Length, 3)))
                    .DefaultIfEmpty(0)
                    .Max();
                nextNo = maxNo + 1;
            }

            return $"{prefix}{nextNo:D3}";
        }

        [HttpGet("next-invoice")]
        public async Task<ActionResult<object>> GetNextInvoice([FromQuery] string? userId)
        {
            var invoiceNo = await GenerateInvoiceNumber(userId ?? "00001");
            return Ok(new { invoiceNo });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTransactionRequest req)
        {
            if (req.Items == null || !req.Items.Any())
                return BadRequest(new CreateTransactionResponse { Success = false, Message = "Keranjang belanja kosong." });

            var userId = (req.IdUser ?? "00001").Trim().PadLeft(5, '0');
            if (userId.Length > 5) userId = userId.Substring(0, 5);

            var user = await _db.MsUsers.FirstOrDefaultAsync(u => u.IdUser == userId && u.Stsrc);
            if (user == null)
                return BadRequest(new CreateTransactionResponse { Success = false, Message = "Data kasir tidak valid." });

            var payment = await _db.LtPaymentMethods.FirstOrDefaultAsync(p => p.IdPaymentMethod == req.IdPaymentMethod && p.Stsrc);
            if (payment == null)
                return BadRequest(new CreateTransactionResponse { Success = false, Message = "Metode pembayaran tidak valid." });

            // Cek stok barang
            var pIds = req.Items.Select(i => i.IdProduct).Distinct().ToList();
            var products = await _db.MsProducts.Where(p => pIds.Contains(p.IdProduct) && p.Stsrc).ToDictionaryAsync(p => p.IdProduct);

            decimal grandTotal = 0;
            var trId = Guid.NewGuid().ToString();
            var details = new List<TrTransactionDetail>();

            foreach (var item in req.Items)
            {
                if (!products.TryGetValue(item.IdProduct, out var prod))
                    return BadRequest(new CreateTransactionResponse { Success = false, Message = "Barang tidak ditemukan di katalog." });

                // Aturan Spesifikasi: Pesan error jika qty melebihi sisa stok
                if (item.Qty > prod.Stock)
                    return BadRequest(new CreateTransactionResponse { Success = false, Message = "Jumlah barang yang dimasukkan melebihi sisa stok." });

                prod.Stock -= item.Qty; // Kurangi sisa stok

                var discountedPrice = prod.Price * (1 - (prod.Discount / 100m));
                var subtotal = discountedPrice * item.Qty;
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
            _db.TrTransactions.Add(new TrTransaction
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

            await _db.SaveChangesAsync();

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
            if (string.IsNullOrWhiteSpace(date) || !DateTime.TryParse(date, out var targetDate))
                return BadRequest("Tanggal transaksi wajib dipilih.");

            if (page < 1) page = 1;
            if (pageSize > 20 || pageSize < 1) pageSize = 20;

            var start = targetDate.Date;
            var end = start.AddDays(1);

            var query = _db.TrTransactions
                .Include(t => t.User)
                .Include(t => t.PaymentMethod)
                .Include(t => t.Details)
                .Where(t => t.Stsrc && t.TransactionDate >= start && t.TransactionDate < end);

            // Hak Akses: Kasir hanya melihat miliknya sendiri, Admin melihat seluruh kasir
            var isAdmin = role != null && role.Equals("Admin", StringComparison.OrdinalIgnoreCase);
            if (!isAdmin && !string.IsNullOrWhiteSpace(userId))
            {
                query = query.Where(t => t.IdUser == userId);
            }

            // Urutan: Ascending berdasarkan TransactionDate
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
