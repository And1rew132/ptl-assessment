namespace PtlWallet.Domain.Wallets;

public sealed class Wallet
{
    private readonly List<WalletTransaction> _transactions = [];

    private Wallet()
    {
    }

    public Wallet(decimal initialBalance, Currency currency)
    {
        Id = Guid.NewGuid();
        Balance = Money.Round(initialBalance);
        Currency = currency.Code;
        Version = Guid.NewGuid();
        CreatedAtUtc = DateTimeOffset.UtcNow;
        RecordTransaction(WalletTransactionType.InitialBalance, Balance, Currency, Balance);
    }

    public Guid Id { get; private set; }

    public decimal Balance { get; private set; }

    public string Currency { get; private set; } = string.Empty;

    public Guid Version { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public IReadOnlyCollection<WalletTransaction> Transactions => _transactions.AsReadOnly();

    public void Add(decimal amount, decimal? requestedAmount = null, string? requestedCurrency = null)
    {
        EnsurePositive(amount);
        Balance = Money.Round(Balance + amount);
        RecordTransaction(WalletTransactionType.AddFunds, amount, requestedCurrency ?? Currency, requestedAmount);
        RefreshVersion();
    }

    public void Subtract(decimal amount, decimal? requestedAmount = null, string? requestedCurrency = null)
    {
        EnsurePositive(amount);

        if (Balance < amount)
        {
            throw new InsufficientFundsException();
        }

        Balance = Money.Round(Balance - amount);
        RecordTransaction(WalletTransactionType.SubtractFunds, amount, requestedCurrency ?? Currency, requestedAmount);
        RefreshVersion();
    }

    public void ForceSubtract(decimal amount, decimal? requestedAmount = null, string? requestedCurrency = null)
    {
        EnsurePositive(amount);
        Balance = Money.Round(Balance - amount);
        RecordTransaction(WalletTransactionType.ForceSubtractFunds, amount, requestedCurrency ?? Currency, requestedAmount);
        RefreshVersion();
    }

    private void RefreshVersion() => Version = Guid.NewGuid();

    private void RecordTransaction(
        WalletTransactionType type,
        decimal walletAmount,
        string requestedCurrency,
        decimal? requestedAmount = null)
    {
        _transactions.Add(new WalletTransaction(
            Id,
            type,
            requestedAmount ?? walletAmount,
            requestedCurrency,
            walletAmount,
            Balance));
    }

    private static void EnsurePositive(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");
        }
    }
}
