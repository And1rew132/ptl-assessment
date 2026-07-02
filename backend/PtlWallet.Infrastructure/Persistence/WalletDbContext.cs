using Microsoft.EntityFrameworkCore;
using PtlWallet.Domain.ExchangeRates;
using PtlWallet.Domain.Wallets;

namespace PtlWallet.Infrastructure.Persistence;

public sealed class WalletDbContext(DbContextOptions<WalletDbContext> options) : DbContext(options)
{
    public DbSet<Wallet> Wallets => Set<Wallet>();

    public DbSet<WalletTransaction> WalletTransactions => Set<WalletTransaction>();

    public DbSet<ExchangeRate> ExchangeRates => Set<ExchangeRate>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Wallet>(entity =>
        {
            entity.ToTable("wallets");
            entity.HasKey(wallet => wallet.Id);
            entity.Property(wallet => wallet.Currency).HasMaxLength(3).IsRequired();
            entity.Property(wallet => wallet.Balance).HasPrecision(18, 4);
            entity.Property(wallet => wallet.Version).IsConcurrencyToken();
            entity.Property(wallet => wallet.CreatedAtUtc).IsRequired();
            entity.HasMany(wallet => wallet.Transactions)
                .WithOne()
                .HasForeignKey(transaction => transaction.WalletId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.Navigation(wallet => wallet.Transactions)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<WalletTransaction>(entity =>
        {
            entity.ToTable("wallet_transactions");
            entity.HasKey(transaction => transaction.Id);
            entity.HasIndex(transaction => new { transaction.WalletId, transaction.CreatedAtUtc });
            entity.Property(transaction => transaction.Type).HasConversion<string>().HasMaxLength(32).IsRequired();
            entity.Property(transaction => transaction.Amount).HasPrecision(18, 4);
            entity.Property(transaction => transaction.Currency).HasMaxLength(3).IsRequired();
            entity.Property(transaction => transaction.WalletAmount).HasPrecision(18, 4);
            entity.Property(transaction => transaction.BalanceAfter).HasPrecision(18, 4);
            entity.Property(transaction => transaction.CreatedAtUtc).IsRequired();
        });

        modelBuilder.Entity<ExchangeRate>(entity =>
        {
            entity.ToTable("exchange_rates");
            entity.HasKey(rate => rate.Id);
            entity.HasIndex(rate => new { rate.RateDate, rate.Currency }).IsUnique();
            entity.Property(rate => rate.Currency).HasMaxLength(3).IsRequired();
            entity.Property(rate => rate.RateToEuro).HasPrecision(18, 8);
            entity.Property(rate => rate.UpdatedAtUtc).IsRequired();
        });
    }
}
