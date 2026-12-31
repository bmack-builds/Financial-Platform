using FinancialPlatform.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FinancialPlatform.Api.Data;

public class FinancialPlatformDbContext : DbContext // DbContext represents a session with the database.
{
    public FinancialPlatformDbContext(
        DbContextOptions<FinancialPlatformDbContext> options)
        : base(options)
    {
    }

    public DbSet<Account> Accounts => Set<Account>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(entity => // we're explicitly mapping C# property names to PostgreSQL column names.
        {
            entity.ToTable("accounts");

            entity.HasKey(a => a.AccountId);

            entity.Property(a => a.AccountId)
                .HasColumnName("account_id")  // this maps C#: AccountId to PostgreSQL: account_id
                .ValueGeneratedOnAdd();

            entity.Property(a => a.AccountName)
                .HasColumnName("account_name")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(a => a.Balance)
                .HasColumnName("balance")
                .HasPrecision(18, 2)
                .IsRequired();
        });
    }
}