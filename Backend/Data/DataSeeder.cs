using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Backend.Models;
using Backend.Services;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data
{
    public static class DataSeeder
    {
        public static void Seed(BeeMartDbContext context)
        {
            context.Database.EnsureCreated();

            // 1. Seed Payment Methods
            if (!context.LtPaymentMethods.Any())
            {
                var methods = new List<LtPaymentMethod>
                {
                    new() { MethodName = "Cash", Stsrc = true, Datein = DateTime.UtcNow, Userin = "SYSTEM" },
                    new() { MethodName = "Debit", Stsrc = true, Datein = DateTime.UtcNow, Userin = "SYSTEM" },
                    new() { MethodName = "Credit", Stsrc = true, Datein = DateTime.UtcNow, Userin = "SYSTEM" }
                };
                context.LtPaymentMethods.AddRange(methods);
                context.SaveChanges();
            }

            // 2. Seed Users
            if (!context.MsUsers.Any())
            {
                var defaultPasswordHash = PasswordHasher.HashPassword("password123");
                var users = new List<MsUser>
                {
                    new() { IdUser = "00001", Username = "admin", FullName = "Administrator", PasswordHash = defaultPasswordHash, Role = "Admin", Stsrc = true, Datein = DateTime.UtcNow, Userin = "SYSTEM" },
                    new() { IdUser = "76985", Username = "steven", FullName = "Steven Ciputra", PasswordHash = defaultPasswordHash, Role = "Cashier", Stsrc = true, Datein = DateTime.UtcNow, Userin = "SYSTEM" },
                    new() { IdUser = "66859", Username = "gabri", FullName = "Gabri", PasswordHash = defaultPasswordHash, Role = "Cashier", Stsrc = true, Datein = DateTime.UtcNow, Userin = "SYSTEM" },
                    new() { IdUser = "55794", Username = "mona", FullName = "Mona", PasswordHash = defaultPasswordHash, Role = "Cashier", Stsrc = true, Datein = DateTime.UtcNow, Userin = "SYSTEM" },
                    new() { IdUser = "78886", Username = "felix", FullName = "Felix", PasswordHash = defaultPasswordHash, Role = "Cashier", Stsrc = true, Datein = DateTime.UtcNow, Userin = "SYSTEM" },
                    new() { IdUser = "55356", Username = "gobuta", FullName = "Gobuta", PasswordHash = defaultPasswordHash, Role = "Cashier", Stsrc = true, Datein = DateTime.UtcNow, Userin = "SYSTEM" }
                };
                context.MsUsers.AddRange(users);
                context.SaveChanges();
            }

            // 3. Seed Products
            if (!context.MsProducts.Any())
            {
                var products = new List<MsProduct>();

                // Special items from mockup
                products.Add(new MsProduct { IdProduct = Guid.NewGuid().ToString(), Name = "Apel Fuji", Weight = 1.0m, Stock = 50, Price = 35000, Discount = 0, Stsrc = true, Datein = DateTime.UtcNow, Userin = "SYSTEM" });
                products.Add(new MsProduct { IdProduct = Guid.NewGuid().ToString(), Name = "Apel Merah", Weight = 1.0m, Stock = 30, Price = 30000, Discount = 5, Stsrc = true, Datein = DateTime.UtcNow, Userin = "SYSTEM" });
                products.Add(new MsProduct { IdProduct = Guid.NewGuid().ToString(), Name = "Apel Hijau", Weight = 1.0m, Stock = 25, Price = 28000, Discount = 0, Stsrc = true, Datein = DateTime.UtcNow, Userin = "SYSTEM" });
                products.Add(new MsProduct { IdProduct = Guid.NewGuid().ToString(), Name = "Susu UHT Full Cream", Weight = 1.0m, Stock = 40, Price = 18000, Discount = 0, Stsrc = true, Datein = DateTime.UtcNow, Userin = "SYSTEM" });

                // Try to locate QUERY CREATE TABLE N INSERT DATA.sql dynamically from project folders
                string? sqlPath = null;
                var candidates = new[]
                {
                    Path.Combine(Directory.GetCurrentDirectory(), "QUERY CREATE TABLE N INSERT DATA.sql"),
                    Path.Combine(Directory.GetCurrentDirectory(), "..", "QUERY CREATE TABLE N INSERT DATA.sql"),
                    Path.Combine(AppContext.BaseDirectory, "QUERY CREATE TABLE N INSERT DATA.sql"),
                    Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "QUERY CREATE TABLE N INSERT DATA.sql"),
                    Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "QUERY CREATE TABLE N INSERT DATA.sql")
                };

                foreach (var candidate in candidates)
                {
                    if (File.Exists(candidate))
                    {
                        sqlPath = Path.GetFullPath(candidate);
                        break;
                    }
                }

                if (sqlPath != null && File.Exists(sqlPath))
                {
                    try
                    {
                        var lines = File.ReadAllLines(sqlPath);
                        var rx = new Regex(@"\(NEWID\(\),\s*'([^']+)',\s*([0-9\.]+),\s*([0-9\.]+),\s*([0-9\.]+),\s*([0-9\.]+)");
                        foreach (var line in lines)
                        {
                            var m = rx.Match(line);
                            if (m.Success)
                            {
                                var name = m.Groups[1].Value.Trim();
                                var weight = decimal.Parse(m.Groups[2].Value);
                                var stock = int.Parse(m.Groups[3].Value);
                                var price = decimal.Parse(m.Groups[4].Value);
                                var discount = decimal.Parse(m.Groups[5].Value);

                                if (!products.Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                                {
                                    products.Add(new MsProduct
                                    {
                                        IdProduct = Guid.NewGuid().ToString(),
                                        Name = name,
                                        Weight = weight,
                                        Stock = stock,
                                        Price = price,
                                        Discount = discount,
                                        Stsrc = true,
                                        Datein = DateTime.UtcNow,
                                        Userin = "SYSTEM"
                                    });
                                }
                            }
                        }
                    }
                    catch
                    {
                        // Ignore file read error, fall back to minimum list
                    }
                }

                context.MsProducts.AddRange(products);
                context.SaveChanges();
            }

            // 4. Seed Mockup History Transactions
            if (!context.TrTransactions.Any())
            {
                var cashMethod = context.LtPaymentMethods.FirstOrDefault(p => p.MethodName == "Cash")?.IdPaymentMethod ?? 1;
                var debitMethod = context.LtPaymentMethods.FirstOrDefault(p => p.MethodName == "Debit")?.IdPaymentMethod ?? 2;
                var creditMethod = context.LtPaymentMethods.FirstOrDefault(p => p.MethodName == "Credit")?.IdPaymentMethod ?? 3;

                var sampleProduct = context.MsProducts.FirstOrDefault() ?? new MsProduct { IdProduct = Guid.NewGuid().ToString(), Name = "Apel Fuji", Price = 35000, Weight = 1, Stock = 50 };

                // Exact rows from Image88.jpg (Date: 2026-09-03)
                var rawMockRows = new[]
                {
                    ("66859030926001", "2026-09-03 08:13", "66859", 3, cashMethod, 10000m),
                    ("55794030926002", "2026-09-03 08:26", "55794", 5, cashMethod, 54000m),
                    ("76985030926005", "2026-09-03 09:05", "76985", 2, creditMethod, 49000m),
                    ("78886030926003", "2026-09-03 09:39", "78886", 4, debitMethod, 50000m),
                    ("55356030926004", "2026-09-03 09:52", "55356", 3, cashMethod, 51000m),
                    ("66859030926006", "2026-09-03 10:18", "66859", 4, debitMethod, 27000m),
                    ("55794030926007", "2026-09-03 10:31", "55794", 2, cashMethod, 50000m),
                    ("78886030926008", "2026-09-03 10:44", "78886", 1, cashMethod, 26000m),
                    ("76985030926010", "2026-09-03 11:10", "76985", 3, creditMethod, 22000m),
                    ("66859030926011", "2026-09-03 11:23", "66859", 1, cashMethod, 52000m),
                    ("55356030926009", "2026-09-03 11:57", "55356", 2, debitMethod, 10000m),
                    ("55356030926014", "2026-09-03 12:02", "55356", 4, cashMethod, 27000m),
                    ("55794030926012", "2026-09-03 12:36", "55794", 1, debitMethod, 33000m),
                    ("78886030926013", "2026-09-03 12:49", "78886", 1, cashMethod, 33000m),
                    ("76985030926015", "2026-09-03 13:15", "76985", 3, debitMethod, 51000m),
                    ("66859030926016", "2026-09-03 13:28", "66859", 2, cashMethod, 20000m),
                    ("55794030926017", "2026-09-03 13:41", "55794", 5, cashMethod, 15000m),
                    ("55356030926019", "2026-09-03 14:07", "55356", 5, cashMethod, 30000m),
                    ("76985030926020", "2026-09-03 14:20", "76985", 4, creditMethod, 47000m),
                    ("78886030926018", "2026-09-03 14:54", "78886", 5, debitMethod, 54000m),
                    // 21st record on 2026-09-03 (page 2)
                    ("76985030926021", "2026-09-03 15:30", "76985", 2, cashMethod, 35000m),
                    // Image78.png record (Date: 2026-09-04)
                    ("76985040926001", "2026-09-04 10:35", "76985", 14, cashMethod, 374000m)
                };

                foreach (var row in rawMockRows)
                {
                    var trId = Guid.NewGuid().ToString();
                    var tr = new TrTransaction
                    {
                        IdTransaction = trId,
                        InvoiceNo = row.Item1,
                        TransactionDate = DateTime.Parse(row.Item2),
                        IdUser = row.Item3,
                        IdPaymentMethod = row.Item5,
                        TotalPrice = row.Item6,
                        Stsrc = true,
                        Datein = DateTime.UtcNow,
                        Userin = "SYSTEM"
                    };
                    context.TrTransactions.Add(tr);

                    var detail = new TrTransactionDetail
                    {
                        IdTransactionDetail = Guid.NewGuid().ToString(),
                        IdTransaction = trId,
                        IdProduct = sampleProduct.IdProduct,
                        Qty = row.Item4,
                        Price = row.Item6 / (row.Item4 > 0 ? row.Item4 : 1),
                        Discount = 0,
                        SubTotal = row.Item6,
                        Stsrc = true,
                        Datein = DateTime.UtcNow,
                        Userin = "SYSTEM"
                    };
                    context.TrTransactionDetails.Add(detail);
                }
                context.SaveChanges();
            }
        }
    }
}
