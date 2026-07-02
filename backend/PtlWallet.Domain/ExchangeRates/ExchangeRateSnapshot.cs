namespace PtlWallet.Domain.ExchangeRates;

public sealed record ExchangeRateSnapshot(DateOnly RateDate, IReadOnlyDictionary<string, decimal> RatesToEuro)
{
    public decimal Convert(decimal amount, string fromCurrency, string toCurrency)
    {
        var sourceRate = GetRate(fromCurrency);
        var targetRate = GetRate(toCurrency);
        var amountInEuro = amount / sourceRate;

        return decimal.Round(amountInEuro * targetRate, 4, MidpointRounding.AwayFromZero);
    }

    private decimal GetRate(string currency)
    {
        var code = currency.Trim().ToUpperInvariant();

        if (code == "EUR")
        {
            return 1m;
        }

        if (RatesToEuro.TryGetValue(code, out var rate))
        {
            return rate;
        }

        throw new MissingExchangeRateException(code, RateDate);
    }
}
