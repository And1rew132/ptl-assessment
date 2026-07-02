namespace PtlWallet.Application.ExchangeRates;

public sealed class ExchangeRateProviderException(string message, Exception? innerException = null)
    : InvalidOperationException(message, innerException);
