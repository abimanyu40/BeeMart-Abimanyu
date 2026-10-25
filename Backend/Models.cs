using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography;
using System.Text;

namespace Backend.Models
{
    [Table("LtPaymentMethod")]
    public class LtPaymentMethod
    {
        [Key] public int IdPaymentMethod { get; set; }
        [MaxLength(50)] public string MethodName { get; set; } = string.Empty;
        public bool Stsrc { get; set; } = true;
        public DateTime Datein { get; set; } = DateTime.Now;
        [MaxLength(36)] public string Userin { get; set; } = "SYSTEM";
        public DateTime? Dateup { get; set; }
        [MaxLength(36)] public string? Userup { get; set; }
    }

    [Table("MsUser")]
    public class MsUser
    {
        [Key, MaxLength(5)] public string IdUser { get; set; } = string.Empty;
        [MaxLength(50)] public string Username { get; set; } = string.Empty;
        [MaxLength(300)] public string FullName { get; set; } = string.Empty;
        [MaxLength(255)] public string PasswordHash { get; set; } = string.Empty;
        [MaxLength(20)] public string Role { get; set; } = string.Empty;
        public bool Stsrc { get; set; } = true;
        public DateTime Datein { get; set; } = DateTime.Now;
        [MaxLength(36)] public string Userin { get; set; } = "SYSTEM";
        public DateTime? Dateup { get; set; }
        [MaxLength(36)] public string? Userup { get; set; }
    }

    [Table("MsProduct")]
    public class MsProduct
    {
        [Key, MaxLength(36)] public string IdProduct { get; set; } = Guid.NewGuid().ToString();
        [MaxLength(100)] public string Name { get; set; } = string.Empty;
        [Column(TypeName = "decimal(10,2)")] public decimal Weight { get; set; }
        public int Stock { get; set; }
        [Column(TypeName = "decimal(18,2)")] public decimal Price { get; set; }
        [Column(TypeName = "decimal(5,2)")] public decimal Discount { get; set; }
        public bool Stsrc { get; set; } = true;
        public DateTime Datein { get; set; } = DateTime.Now;
        [MaxLength(36)] public string Userin { get; set; } = "SYSTEM";
        public DateTime? Dateup { get; set; }
        [MaxLength(36)] public string? Userup { get; set; }
    }

    [Table("TrTransaction")]
    public class TrTransaction
    {
        [Key, MaxLength(36)] public string IdTransaction { get; set; } = Guid.NewGuid().ToString();
        [MaxLength(20)] public string InvoiceNo { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; } = DateTime.Now;
        [MaxLength(5)] public string IdUser { get; set; } = string.Empty;
        public int IdPaymentMethod { get; set; }
        [Column(TypeName = "decimal(18,2)")] public decimal TotalPrice { get; set; }
        public bool Stsrc { get; set; } = true;
        public DateTime Datein { get; set; } = DateTime.Now;
        [MaxLength(36)] public string Userin { get; set; } = "SYSTEM";
        public DateTime? Dateup { get; set; }
        [MaxLength(36)] public string? Userup { get; set; }

        public MsUser? User { get; set; }
        public LtPaymentMethod? PaymentMethod { get; set; }
        public List<TrTransactionDetail> Details { get; set; } = new();
    }

    [Table("TrTransactionDetail")]
    public class TrTransactionDetail
    {
        [Key, MaxLength(36)] public string IdTransactionDetail { get; set; } = Guid.NewGuid().ToString();
        [MaxLength(36)] public string IdTransaction { get; set; } = string.Empty;
        [MaxLength(36)] public string IdProduct { get; set; } = string.Empty;
        public int Qty { get; set; }
        [Column(TypeName = "decimal(18,2)")] public decimal Price { get; set; }
        [Column(TypeName = "decimal(5,2)")] public decimal Discount { get; set; }
        [Column(TypeName = "decimal(18,2)")] public decimal SubTotal { get; set; }
        public bool Stsrc { get; set; } = true;
        public DateTime Datein { get; set; } = DateTime.Now;
        [MaxLength(36)] public string Userin { get; set; } = "SYSTEM";
        public DateTime? Dateup { get; set; }
        [MaxLength(36)] public string? Userup { get; set; }

        public TrTransaction? Transaction { get; set; }
        public MsProduct? Product { get; set; }
    }

    public record LoginRequest(string Username = "", string Password = "", string Role = "");
    public record RegisterRequest(string Username = "", string FullName = "", string Password = "", string RePassword = "", string Role = "");
    public record CreateTransactionItemDto(string IdProduct = "", int Qty = 0);
    public record CreateTransactionRequest(string IdUser = "", int IdPaymentMethod = 0, List<CreateTransactionItemDto>? Items = null);

    public static class SimpleHash
    {
        public static string Sha256(string text) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))).ToLower();

        public static bool Verify(string password, string hash) =>
            string.Equals(Sha256(password), hash, StringComparison.OrdinalIgnoreCase);
    }
}
