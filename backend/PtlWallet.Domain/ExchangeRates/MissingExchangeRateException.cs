namespace PtlWallet.Domain.ExchangeRates;

public sealed class MissingExchangeRateException(string currency, DateOnly rateDate)
    : InvalidOperationException($"No exchange rate available for {currency} on {rateDate:yyyy-MM-dd}.")
{
    public string Currency { get; } = currency;

    public DateOnly RateDate { get; } = rateDate;
}
