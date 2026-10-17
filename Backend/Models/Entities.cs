using System;
using System.Collections.Generic;

namespace Backend.Models
{
    public class LtPaymentMethod
    {
        public int IdPaymentMethod { get; set; }
        public string MethodName { get; set; } = string.Empty;
        public bool Stsrc { get; set; } = true;
        public DateTime Datein { get; set; } = DateTime.UtcNow;
        public string Userin { get; set; } = "SYSTEM";
        public DateTime? Dateup { get; set; }
        public string? Userup { get; set; }

        public ICollection<TrTransaction> Transactions { get; set; } = new List<TrTransaction>();
    }

    public class MsUser
    {
        public string IdUser { get; set; } = string.Empty; // 5 characters
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // "Admin" or "Cashier"
        public bool Stsrc { get; set; } = true;
        public DateTime Datein { get; set; } = DateTime.UtcNow;
        public string Userin { get; set; } = "SYSTEM";
        public DateTime? Dateup { get; set; }
        public string? Userup { get; set; }

        public ICollection<TrTransaction> Transactions { get; set; } = new List<TrTransaction>();
    }

    public class MsProduct
    {
        public string IdProduct { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public decimal Weight { get; set; }
        public int Stock { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; } = 0;
        public bool Stsrc { get; set; } = true;
        public DateTime Datein { get; set; } = DateTime.UtcNow;
        public string Userin { get; set; } = "SYSTEM";
        public DateTime? Dateup { get; set; }
        public string? Userup { get; set; }

        public ICollection<TrTransactionDetail> TransactionDetails { get; set; } = new List<TrTransactionDetail>();
    }

    public class TrTransaction
    {
        public string IdTransaction { get; set; } = Guid.NewGuid().ToString();
        public string InvoiceNo { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; } = DateTime.Now;
        public string IdUser { get; set; } = string.Empty;
        public int IdPaymentMethod { get; set; }
        public decimal TotalPrice { get; set; }
        public bool Stsrc { get; set; } = true;
        public DateTime Datein { get; set; } = DateTime.UtcNow;
        public string Userin { get; set; } = "SYSTEM";
        public DateTime? Dateup { get; set; }
        public string? Userup { get; set; }

        public MsUser? User { get; set; }
        public LtPaymentMethod? PaymentMethod { get; set; }
        public ICollection<TrTransactionDetail> Details { get; set; } = new List<TrTransactionDetail>();
    }

    public class TrTransactionDetail
    {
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
        public DateTime? Dateup { get; set; }
        public string? Userup { get; set; }

        public TrTransaction? Transaction { get; set; }
        public MsProduct? Product { get; set; }
    }
}
