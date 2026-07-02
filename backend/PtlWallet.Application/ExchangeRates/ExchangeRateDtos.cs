namespace PtlWallet.Application.ExchangeRates;

public sealed record ExchangeRateResponse(DateOnly RateDate, string Currency, decimal RateToEuro);
