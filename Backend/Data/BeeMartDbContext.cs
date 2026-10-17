using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data
{
    public class BeeMartDbContext : DbContext
    {
        public BeeMartDbContext(DbContextOptions<BeeMartDbContext> options) : base(options)
        {
        }

        public DbSet<LtPaymentMethod> LtPaymentMethods { get; set; } = null!;
        public DbSet<MsUser> MsUsers { get; set; } = null!;
        public DbSet<MsProduct> MsProducts { get; set; } = null!;
        public DbSet<TrTransaction> TrTransactions { get; set; } = null!;
        public DbSet<TrTransactionDetail> TrTransactionDetails { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // LtPaymentMethod
            modelBuilder.Entity<LtPaymentMethod>(entity =>
            {
                entity.ToTable("LtPaymentMethod");
                entity.HasKey(e => e.IdPaymentMethod);
                entity.Property(e => e.IdPaymentMethod).ValueGeneratedOnAdd();
                entity.Property(e => e.MethodName).HasMaxLength(50).IsRequired();
                entity.Property(e => e.Stsrc).IsRequired();
                entity.Property(e => e.Datein).IsRequired();
                entity.Property(e => e.Userin).HasMaxLength(36).IsRequired();
                entity.Property(e => e.Userup).HasMaxLength(36);
            });

            // MsUser
            modelBuilder.Entity<MsUser>(entity =>
            {
                entity.ToTable("MsUser");
                entity.HasKey(e => e.IdUser);
                entity.Property(e => e.IdUser).HasMaxLength(5).IsRequired();
                entity.Property(e => e.Username).HasMaxLength(50).IsRequired();
                entity.HasIndex(e => e.Username).IsUnique();
                entity.Property(e => e.FullName).HasMaxLength(300).IsRequired();
                entity.Property(e => e.PasswordHash).HasMaxLength(255).IsRequired();
                entity.Property(e => e.Role).HasMaxLength(20).IsRequired();
                entity.Property(e => e.Stsrc).IsRequired();
                entity.Property(e => e.Datein).IsRequired();
                entity.Property(e => e.Userin).HasMaxLength(36).IsRequired();
                entity.Property(e => e.Userup).HasMaxLength(36);
            });

            // MsProduct
            modelBuilder.Entity<MsProduct>(entity =>
            {
                entity.ToTable("MsProduct");
                entity.HasKey(e => e.IdProduct);
                entity.Property(e => e.IdProduct).HasMaxLength(36).IsRequired();
                entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
                entity.HasIndex(e => e.Name);
                entity.Property(e => e.Weight).HasColumnType("decimal(10, 2)").IsRequired();
                entity.Property(e => e.Stock).IsRequired();
                entity.Property(e => e.Price).HasColumnType("decimal(18, 2)").IsRequired();
                entity.Property(e => e.Discount).HasColumnType("decimal(5, 2)").HasDefaultValue(0);
                entity.Property(e => e.Stsrc).IsRequired();
                entity.Property(e => e.Datein).IsRequired();
                entity.Property(e => e.Userin).HasMaxLength(36).IsRequired();
                entity.Property(e => e.Userup).HasMaxLength(36);
            });

            // TrTransaction
            modelBuilder.Entity<TrTransaction>(entity =>
            {
                entity.ToTable("TrTransaction");
                entity.HasKey(e => e.IdTransaction);
                entity.Property(e => e.IdTransaction).HasMaxLength(36).IsRequired();
                entity.Property(e => e.InvoiceNo).HasMaxLength(20).IsRequired();
                entity.HasIndex(e => e.InvoiceNo).IsUnique();
                entity.Property(e => e.TransactionDate).IsRequired();
                entity.HasIndex(e => e.TransactionDate);
                entity.Property(e => e.IdUser).HasMaxLength(5).IsRequired();
                entity.HasIndex(e => e.IdUser);
                entity.Property(e => e.IdPaymentMethod).IsRequired();
                entity.HasIndex(e => e.IdPaymentMethod);
                entity.Property(e => e.TotalPrice).HasColumnType("decimal(18, 2)").IsRequired();
                entity.Property(e => e.Stsrc).IsRequired();
                entity.Property(e => e.Datein).IsRequired();
                entity.Property(e => e.Userin).HasMaxLength(36).IsRequired();
                entity.Property(e => e.Userup).HasMaxLength(36);

                entity.HasOne(e => e.User)
                      .WithMany(u => u.Transactions)
                      .HasForeignKey(e => e.IdUser)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.PaymentMethod)
                      .WithMany(p => p.Transactions)
                      .HasForeignKey(e => e.IdPaymentMethod)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // TrTransactionDetail
            modelBuilder.Entity<TrTransactionDetail>(entity =>
            {
                entity.ToTable("TrTransactionDetail");
                entity.HasKey(e => e.IdTransactionDetail);
                entity.Property(e => e.IdTransactionDetail).HasMaxLength(36).IsRequired();
                entity.Property(e => e.IdTransaction).HasMaxLength(36).IsRequired();
                entity.HasIndex(e => e.IdTransaction);
                entity.Property(e => e.IdProduct).HasMaxLength(36).IsRequired();
                entity.HasIndex(e => e.IdProduct);
                entity.Property(e => e.Qty).IsRequired();
                entity.Property(e => e.Price).HasColumnType("decimal(18, 2)").IsRequired();
                entity.Property(e => e.Discount).HasColumnType("decimal(5, 2)").HasDefaultValue(0);
                entity.Property(e => e.SubTotal).HasColumnType("decimal(18, 2)").IsRequired();
                entity.Property(e => e.Stsrc).IsRequired();
                entity.Property(e => e.Datein).IsRequired();
                entity.Property(e => e.Userin).HasMaxLength(36).IsRequired();
                entity.Property(e => e.Userup).HasMaxLength(36);

                entity.HasOne(e => e.Transaction)
                      .WithMany(t => t.Details)
                      .HasForeignKey(e => e.IdTransaction)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Product)
                      .WithMany(p => p.TransactionDetails)
                      .HasForeignKey(e => e.IdProduct)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
