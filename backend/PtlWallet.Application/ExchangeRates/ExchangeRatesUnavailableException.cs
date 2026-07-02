namespace PtlWallet.Application.ExchangeRates;

public sealed class ExchangeRatesUnavailableException()
    : InvalidOperationException("No exchange rates have been imported yet.");
