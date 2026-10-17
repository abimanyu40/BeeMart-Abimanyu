using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography;
using System.Text;

namespace Backend.Models
{
    // ==============================================================
    // 1. DATABASE ENTITIES (Sesuai Tabel SQL Server & SQLite)
    // ==============================================================

    [Table("LtPaymentMethod")]
    public class LtPaymentMethod
    {
        [Key]
        public int IdPaymentMethod { get; set; }
        public string MethodName { get; set; } = string.Empty;
        public bool Stsrc { get; set; } = true;
        public DateTime Datein { get; set; } = DateTime.UtcNow;
        public string Userin { get; set; } = "SYSTEM";
    }

    [Table("MsUser")]
    public class MsUser
    {
        [Key]
        [MaxLength(5)]
        public string IdUser { get; set; } = string.Empty; // 5 digit ID (misal: "00001", "76985")
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // "Admin" atau "Cashier"
        public bool Stsrc { get; set; } = true;
        public DateTime Datein { get; set; } = DateTime.UtcNow;
        public string Userin { get; set; } = "SYSTEM";
    }

    [Table("MsProduct")]
    public class MsProduct
    {
        [Key]
        public string IdProduct { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public decimal Weight { get; set; }
        public int Stock { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; } = 0;
        public bool Stsrc { get; set; } = true;
        public DateTime Datein { get; set; } = DateTime.UtcNow;
        public string Userin { get; set; } = "SYSTEM";
    }

    [Table("TrTransaction")]
    public class TrTransaction
    {
        [Key]
        public string IdTransaction { get; set; } = Guid.NewGuid().ToString();
        public string InvoiceNo { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; } = DateTime.Now;
        public string IdUser { get; set; } = string.Empty;
        public int IdPaymentMethod { get; set; }
        public decimal TotalPrice { get; set; }
        public bool Stsrc { get; set; } = true;
        public DateTime Datein { get; set; } = DateTime.UtcNow;
        public string Userin { get; set; } = "SYSTEM";

        public MsUser? User { get; set; }
        public LtPaymentMethod? PaymentMethod { get; set; }
        public List<TrTransactionDetail> Details { get; set; } = new();
    }

    [Table("TrTransactionDetail")]
    public class TrTransactionDetail
    {
        [Key]
        public string IdTransactionDetail { get; set; } = Guid.NewGuid().ToString();
        public string IdTransaction { get; set; } = string.Empty;
        public string IdProduct { get; set; } = string.Empty;
        public int Qty { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; } = 0;
        public decimal SubTotal { get; set; }
        public bool Stsrc { get; set; } = true;
        public DateTime Datein { get; set; } = DateTime.UtcNow;
        public string Userin { get; set; } = "SYSTEM";

        public TrTransaction? Transaction { get; set; }
        public MsProduct? Product { get; set; }
    }

    // ==============================================================
    // 2. DATA TRANSFER OBJECTS (DTO Request & Response API)
    // ==============================================================

    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }

    public class LoginResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public UserDto? User { get; set; }
    }

    public class RegisterRequest
    {
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string RePassword { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }

    public class RegisterResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public UserDto? User { get; set; }
    }

    public class UserDto
    {
        public string IdUser { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }

    public class ProductDto
    {
        public string IdProduct { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Weight { get; set; }
        public int Stock { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
    }

    public class PaymentMethodDto
    {
        public int IdPaymentMethod { get; set; }
        public string MethodName { get; set; } = string.Empty;
    }

    public class CreateTransactionItemDto
    {
        public string IdProduct { get; set; } = string.Empty;
        public int Qty { get; set; }
    }

    public class CreateTransactionRequest
    {
        public string IdUser { get; set; } = string.Empty;
        public int IdPaymentMethod { get; set; }
        public List<CreateTransactionItemDto> Items { get; set; } = new();
    }

    public class CreateTransactionResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? InvoiceNo { get; set; }
        public string? NextInvoiceNo { get; set; }
    }

    public class TransactionHistoryItemDto
    {
        public string InvoiceNo { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; }
        public string Cashier { get; set; } = string.Empty;
        public int JmlItem { get; set; }
        public string Pembayaran { get; set; } = string.Empty;
        public decimal TotalPrice { get; set; }
    }

    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / (PageSize > 0 ? PageSize : 1));
    }

    // ==============================================================
    // 3. HELPER HASH SEDERHANA (1 Baris Standard SHA-256)
    // ==============================================================
    public static class SimpleHash
    {
        public static string Sha256(string text)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(text));
            return Convert.ToHexString(bytes).ToLower();
        }

        public static bool Verify(string password, string hash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(hash)) return false;

            // Dukung verifikasi hash lama (PBKDF2) jika ada di database bawaan
            if (hash.StartsWith("10000."))
            {
                try
                {
                    var parts = hash.Split('.', 3);
                    var salt = Convert.FromBase64String(parts[1]);
                    var key = Convert.FromBase64String(parts[2]);
                    using var alg = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256);
                    if (CryptographicOperations.FixedTimeEquals(key, alg.GetBytes(32))) return true;
                }
                catch { }
            }

            var sha = Sha256(password);
            return string.Equals(sha, hash, StringComparison.OrdinalIgnoreCase) ||
                   hash.Contains(sha, StringComparison.OrdinalIgnoreCase) ||
                   hash == password;
        }
    }
}
