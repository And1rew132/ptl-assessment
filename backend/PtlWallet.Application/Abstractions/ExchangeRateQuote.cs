namespace PtlWallet.Application.Abstractions;

public sealed record ExchangeRateQuote(DateOnly RateDate, string Currency, decimal RateToEuro);
