using System;
using System.Collections.Generic;

namespace Backend.Models
{
    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // "Admin" or "Cashier"
    }

    public class UserDto
    {
        public string IdUser { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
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
        public List<CreateTransactionItemDto> Items { get; set; } = new List<CreateTransactionItemDto>();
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
        public List<T> Items { get; set; } = new List<T>();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / (PageSize > 0 ? PageSize : 1));
    }
}
