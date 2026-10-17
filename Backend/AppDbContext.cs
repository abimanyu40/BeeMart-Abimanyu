using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data
{
    public class BeeMartDbContext : DbContext
    {
        public BeeMartDbContext(DbContextOptions<BeeMartDbContext> options) : base(options) { }

        public DbSet<LtPaymentMethod> LtPaymentMethods => Set<LtPaymentMethod>();
        public DbSet<MsUser> MsUsers => Set<MsUser>();
        public DbSet<MsProduct> MsProducts => Set<MsProduct>();
        public DbSet<TrTransaction> TrTransactions => Set<TrTransaction>();
        public DbSet<TrTransactionDetail> TrTransactionDetails => Set<TrTransactionDetail>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relasi Transaksi -> User
            modelBuilder.Entity<TrTransaction>()
                .HasOne(t => t.User)
                .WithMany()
                .HasForeignKey(t => t.IdUser)
                .OnDelete(DeleteBehavior.Restrict);

            // Relasi Transaksi -> Metode Pembayaran
            modelBuilder.Entity<TrTransaction>()
                .HasOne(t => t.PaymentMethod)
                .WithMany()
                .HasForeignKey(t => t.IdPaymentMethod)
                .OnDelete(DeleteBehavior.Restrict);

            // Relasi Transaksi -> Detail Keranjang
            modelBuilder.Entity<TrTransaction>()
                .HasMany(t => t.Details)
                .WithOne(d => d.Transaction)
                .HasForeignKey(d => d.IdTransaction)
                .OnDelete(DeleteBehavior.Cascade);

            // Relasi Detail -> Produk
            modelBuilder.Entity<TrTransactionDetail>()
                .HasOne(d => d.Product)
                .WithMany()
                .HasForeignKey(d => d.IdProduct)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public static class DataSeeder
    {
        public static void Seed(BeeMartDbContext context)
        {
            context.Database.EnsureCreated();

            // 1. Seed Metode Pembayaran
            if (!context.LtPaymentMethods.Any())
            {
                context.LtPaymentMethods.AddRange(
                    new LtPaymentMethod { MethodName = "Cash" },
                    new LtPaymentMethod { MethodName = "Debit" },
                    new LtPaymentMethod { MethodName = "Credit" }
                );
                context.SaveChanges();
            }

            // 2. Seed Master User (Password: password123 di-hash SHA-256)
            if (!context.MsUsers.Any())
            {
                var hash = SimpleHash.Sha256("password123");
                context.MsUsers.AddRange(
                    new MsUser { IdUser = "00001", Username = "admin", FullName = "Administrator", PasswordHash = hash, Role = "Admin" },
                    new MsUser { IdUser = "76985", Username = "steven", FullName = "Steven Ciputra", PasswordHash = hash, Role = "Cashier" },
                    new MsUser { IdUser = "66859", Username = "gabri", FullName = "Gabri", PasswordHash = hash, Role = "Cashier" },
                    new MsUser { IdUser = "55794", Username = "mona", FullName = "Mona", PasswordHash = hash, Role = "Cashier" },
                    new MsUser { IdUser = "78886", Username = "felix", FullName = "Felix", PasswordHash = hash, Role = "Cashier" },
                    new MsUser { IdUser = "55356", Username = "gobuta", FullName = "Gobuta", PasswordHash = hash, Role = "Cashier" }
                );
                context.SaveChanges();
            }

            // 3. Seed Produk
            if (!context.MsProducts.Any())
            {
                var products = new List<MsProduct>
                {
                    new() { Name = "Apel Fuji", Weight = 1.0m, Stock = 50, Price = 35000, Discount = 0 },
                    new() { Name = "Apel Merah", Weight = 1.0m, Stock = 30, Price = 30000, Discount = 5 },
                    new() { Name = "Apel Hijau", Weight = 1.0m, Stock = 25, Price = 28000, Discount = 0 },
                    new() { Name = "Susu UHT Full Cream", Weight = 1.0m, Stock = 40, Price = 18000, Discount = 0 }
                };

                // Coba baca produk tambahan dari file SQL jika ada
                var candidates = new[] {
                    "QUERY CREATE TABLE N INSERT DATA.sql",
                    "../QUERY CREATE TABLE N INSERT DATA.sql",
                    "../../QUERY CREATE TABLE N INSERT DATA.sql"
                };
                foreach (var path in candidates)
                {
                    if (File.Exists(path))
                    {
                        try
                        {
                            var rx = new Regex(@"\(NEWID\(\),\s*'([^']+)',\s*([0-9\.]+),\s*([0-9\.]+),\s*([0-9\.]+),\s*([0-9\.]+)");
                            foreach (var line in File.ReadLines(path))
                            {
                                var m = rx.Match(line);
                                if (m.Success && !products.Any(p => p.Name.Equals(m.Groups[1].Value.Trim(), StringComparison.OrdinalIgnoreCase)))
                                {
                                    products.Add(new MsProduct
                                    {
                                        Name = m.Groups[1].Value.Trim(),
                                        Weight = decimal.Parse(m.Groups[2].Value),
                                        Stock = int.Parse(m.Groups[3].Value),
                                        Price = decimal.Parse(m.Groups[4].Value),
                                        Discount = decimal.Parse(m.Groups[5].Value)
                                    });
                                }
                            }
                        }
                        catch { }
                        break;
                    }
                }

                context.MsProducts.AddRange(products);
                context.SaveChanges();
            }

            // 4. Seed Riwayat Transaksi (Sesuai Mockup Ujian tanggal 2026-09-03)
            if (!context.TrTransactions.Any())
            {
                var cashId = context.LtPaymentMethods.FirstOrDefault(p => p.MethodName == "Cash")?.IdPaymentMethod ?? 1;
                var debitId = context.LtPaymentMethods.FirstOrDefault(p => p.MethodName == "Debit")?.IdPaymentMethod ?? 2;
                var creditId = context.LtPaymentMethods.FirstOrDefault(p => p.MethodName == "Credit")?.IdPaymentMethod ?? 3;
                var sampleProduct = context.MsProducts.First();

                var rawRows = new[]
                {
                    ("66859030926001", "2026-09-03 08:13", "66859", 3, cashId, 10000m),
                    ("55794030926002", "2026-09-03 08:26", "55794", 5, cashId, 54000m),
                    ("76985030926005", "2026-09-03 09:05", "76985", 2, creditId, 49000m),
                    ("78886030926003", "2026-09-03 09:39", "78886", 4, debitId, 50000m),
                    ("55356030926004", "2026-09-03 09:52", "55356", 3, cashId, 51000m),
                    ("66859030926006", "2026-09-03 10:18", "66859", 4, debitId, 27000m),
                    ("55794030926007", "2026-09-03 10:31", "55794", 2, cashId, 50000m),
                    ("78886030926008", "2026-09-03 10:44", "78886", 1, cashId, 26000m),
                    ("76985030926010", "2026-09-03 11:10", "76985", 3, creditId, 22000m),
                    ("66859030926011", "2026-09-03 11:23", "66859", 1, cashId, 52000m),
                    ("55356030926009", "2026-09-03 11:57", "55356", 2, debitId, 10000m),
                    ("55356030926014", "2026-09-03 12:02", "55356", 4, cashId, 27000m),
                    ("55794030926012", "2026-09-03 12:36", "55794", 1, debitId, 33000m),
                    ("78886030926013", "2026-09-03 12:49", "78886", 1, cashId, 33000m),
                    ("76985030926015", "2026-09-03 13:15", "76985", 3, debitId, 51000m),
                    ("66859030926016", "2026-09-03 13:28", "66859", 2, cashId, 20000m),
                    ("55794030926017", "2026-09-03 13:41", "55794", 5, cashId, 15000m),
                    ("55356030926019", "2026-09-03 14:07", "55356", 5, cashId, 30000m),
                    ("76985030926020", "2026-09-03 14:20", "76985", 4, creditId, 47000m),
                    ("78886030926018", "2026-09-03 14:54", "78886", 5, debitId, 54000m),
                    ("76985030926021", "2026-09-03 15:30", "76985", 2, cashId, 35000m)
                };

                foreach (var row in rawRows)
                {
                    var trId = Guid.NewGuid().ToString();
                    context.TrTransactions.Add(new TrTransaction
                    {
                        IdTransaction = trId,
                        InvoiceNo = row.Item1,
                        TransactionDate = DateTime.Parse(row.Item2),
                        IdUser = row.Item3,
                        IdPaymentMethod = row.Item5,
                        TotalPrice = row.Item6
                    });

                    context.TrTransactionDetails.Add(new TrTransactionDetail
                    {
                        IdTransaction = trId,
                        IdProduct = sampleProduct.IdProduct,
                        Qty = row.Item4,
                        Price = row.Item6 / (row.Item4 > 0 ? row.Item4 : 1),
                        Discount = 0,
                        SubTotal = row.Item6
                    });
                }
                context.SaveChanges();
            }
        }
    }
}
