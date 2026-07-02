using PtlWallet.Application.Abstractions;
using PtlWallet.Domain.ExchangeRates;

namespace PtlWallet.Application.ExchangeRates;

public sealed class ExchangeRateImportService(
    IExchangeRateProvider exchangeRateProvider,
    IExchangeRateRepository exchangeRateRepository)
{
    public async Task ImportLatestAsync(CancellationToken cancellationToken = default)
    {
        var quotes = await exchangeRateProvider.GetDailyRatesAsync(cancellationToken);

        if (quotes.Count == 0)
        {
            throw new ExchangeRatesUnavailableException();
        }

        IReadOnlyCollection<ExchangeRate> rates;

        try
        {
            rates = quotes
                .Select(rate => new ExchangeRate(rate.RateDate, rate.Currency, rate.RateToEuro))
                .ToArray();
        }
        catch (ArgumentException exception)
        {
            throw new ExchangeRateProviderException("Exchange-rate provider returned invalid rate data.", exception);
        }

        await exchangeRateRepository.UpsertDailyRatesAsync(rates, cancellationToken);
    }

    public async Task<IReadOnlyCollection<ExchangeRateResponse>> GetLatestAsync(CancellationToken cancellationToken = default)
    {
        var rates = await exchangeRateRepository.GetLatestRatesAsync(cancellationToken);

        return rates
            .OrderBy(rate => rate.Currency)
            .Select(rate => new ExchangeRateResponse(rate.RateDate, rate.Currency, rate.RateToEuro))
            .ToArray();
    }
}
