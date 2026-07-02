namespace PtlWallet.Domain.Wallets;

public sealed class Wallet
{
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
    }

    public Guid Id { get; private set; }

    public decimal Balance { get; private set; }

    public string Currency { get; private set; } = string.Empty;

    public Guid Version { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public void Add(decimal amount)
    {
        EnsurePositive(amount);
        Balance = Money.Round(Balance + amount);
        RefreshVersion();
    }

    public void Subtract(decimal amount)
    {
        EnsurePositive(amount);

        if (Balance < amount)
        {
            throw new InsufficientFundsException();
        }

        Balance = Money.Round(Balance - amount);
        RefreshVersion();
    }

    public void ForceSubtract(decimal amount)
    {
        EnsurePositive(amount);
        Balance = Money.Round(Balance - amount);
        RefreshVersion();
    }

    private void RefreshVersion() => Version = Guid.NewGuid();

    private static void EnsurePositive(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");
        }
    }
}
