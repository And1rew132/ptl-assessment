using PtlWallet.Domain.ExchangeRates;

namespace PtlWallet.Application.Abstractions;

public interface IExchangeRateRepository
{
    Task<ExchangeRateSnapshot> GetLatestSnapshotAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<ExchangeRate>> GetLatestRatesAsync(CancellationToken cancellationToken = default);

    Task UpsertDailyRatesAsync(IEnumerable<ExchangeRate> rates, CancellationToken cancellationToken = default);
}
