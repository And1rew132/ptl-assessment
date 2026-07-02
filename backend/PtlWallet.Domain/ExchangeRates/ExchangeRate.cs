using PtlWallet.Domain.Wallets;

namespace PtlWallet.Domain.ExchangeRates;

public sealed class ExchangeRate
{
    private ExchangeRate()
    {
    }

    public ExchangeRate(DateOnly rateDate, string currency, decimal rateToEuro)
    {
        RateDate = rateDate;
        Currency = new Currency(currency).Code;
        RateToEuro = ValidateRate(rateToEuro);
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    public int Id { get; private set; }

    public DateOnly RateDate { get; private set; }

    public string Currency { get; private set; } = string.Empty;

    public decimal RateToEuro { get; private set; }

    public DateTimeOffset UpdatedAtUtc { get; private set; }

    public void Update(decimal rateToEuro)
    {
        RateToEuro = ValidateRate(rateToEuro);
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    private static decimal ValidateRate(decimal rateToEuro)
    {
        if (rateToEuro <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(rateToEuro), "Exchange rate must be greater than zero.");
        }

        return rateToEuro;
    }
}
