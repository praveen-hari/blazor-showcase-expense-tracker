using Microsoft.EntityFrameworkCore;
using ExpenseTracker.Models;

namespace ExpenseTracker.Data
{
    public class ExpenseDbContext : DbContext
    {
        public ExpenseDbContext(DbContextOptions<ExpenseDbContext> options) : base(options)
        {
        }

        public DbSet<ExpenseData> Expenses { get; set; } = null!;
        public DbSet<CategoryData> Categories { get; set; } = null!;
        public DbSet<UserInfo> Users { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure ExpenseData
            modelBuilder.Entity<ExpenseData>(entity =>
            {
                entity.HasKey(e => e.UniqueId);
                entity.Property(e => e.UniqueId).HasMaxLength(20).IsRequired();
                entity.Property(e => e.Category).HasMaxLength(50).IsRequired();
                entity.Property(e => e.PaymentMode).HasMaxLength(30).IsRequired();
                entity.Property(e => e.TransactionType).HasMaxLength(20).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.MonthShort).HasMaxLength(10);
                entity.Property(e => e.MonthFull).HasMaxLength(30);
                entity.Property(e => e.FormattedDate).HasMaxLength(50);
                entity.HasIndex(e => e.DateTime);
                entity.HasIndex(e => e.TransactionType);
            });

            // Configure CategoryData
            modelBuilder.Entity<CategoryData>(entity =>
            {
                entity.HasKey(c => c.CategoryId);
                entity.Property(c => c.Class).HasMaxLength(100).IsRequired();
                entity.Property(c => c.Category).HasMaxLength(50).IsRequired();
                entity.Property(c => c.Id).HasMaxLength(50).IsRequired();
                entity.HasIndex(c => c.Category).IsUnique();
            });

            // Configure UserInfo
            modelBuilder.Entity<UserInfo>(entity =>
            {
                entity.HasKey(u => u.UserId);
                entity.Property(u => u.FirstName).HasMaxLength(50).IsRequired();
                entity.Property(u => u.FullName).HasMaxLength(100).IsRequired();
                entity.Property(u => u.Email).HasMaxLength(100).IsRequired();
                entity.HasIndex(u => u.Email).IsUnique();
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
