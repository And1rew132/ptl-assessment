namespace PtlWallet.Domain.Wallets;

public sealed class WalletTransaction
{
    private WalletTransaction()
    {
    }

    private WalletTransaction(
        Guid walletId,
        WalletTransactionType type,
        decimal amount,
        string currency,
        decimal walletAmount,
        decimal balanceAfter)
    {
        Id = Guid.NewGuid();
        WalletId = walletId;
        Type = type;
        Amount = Money.Round(amount);
        Currency = new Currency(currency).Code;
        WalletAmount = Money.Round(walletAmount);
        BalanceAfter = Money.Round(balanceAfter);
        CreatedAtUtc = DateTimeOffset.UtcNow;
    }

    public static WalletTransaction InitialBalance(Wallet wallet)
    {
        return new WalletTransaction(
            wallet.Id,
            WalletTransactionType.InitialBalance,
            wallet.Balance,
            wallet.Currency,
            wallet.Balance,
            wallet.Balance);
    }

    public static WalletTransaction BalanceModification(
        Wallet wallet,
        WalletTransactionType type,
        decimal requestedAmount,
        string requestedCurrency,
        decimal walletAmount)
    {
        return new WalletTransaction(
            wallet.Id,
            type,
            requestedAmount,
            requestedCurrency,
            walletAmount,
            wallet.Balance);
    }

    public Guid Id { get; private set; }

    public Guid WalletId { get; private set; }

    public WalletTransactionType Type { get; private set; }

    public decimal Amount { get; private set; }

    public string Currency { get; private set; } = string.Empty;

    public decimal WalletAmount { get; private set; }

    public decimal BalanceAfter { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }
}
