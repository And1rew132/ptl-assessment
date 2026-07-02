namespace PtlWallet.Application.Abstractions;

public interface IExchangeRateProvider
{
    Task<IReadOnlyCollection<ExchangeRateQuote>> GetDailyRatesAsync(CancellationToken cancellationToken = default);
}
