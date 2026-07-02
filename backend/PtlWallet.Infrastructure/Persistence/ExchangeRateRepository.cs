using Microsoft.EntityFrameworkCore;
using PtlWallet.Application.Abstractions;
using PtlWallet.Application.ExchangeRates;
using PtlWallet.Domain.ExchangeRates;

namespace PtlWallet.Infrastructure.Persistence;

public sealed class ExchangeRateRepository(WalletDbContext dbContext) : IExchangeRateRepository
{
    public async Task<ExchangeRateSnapshot> GetLatestSnapshotAsync(CancellationToken cancellationToken = default)
    {
        var rates = await GetLatestRatesAsync(cancellationToken);

        if (rates.Count == 0)
        {
            throw new ExchangeRatesUnavailableException();
        }

        return new ExchangeRateSnapshot(
            rates.First().RateDate,
            rates.ToDictionary(rate => rate.Currency, rate => rate.RateToEuro));
    }

    public async Task<IReadOnlyCollection<ExchangeRate>> GetLatestRatesAsync(CancellationToken cancellationToken = default)
    {
        var latestDate = await dbContext.ExchangeRates
            .MaxAsync(rate => (DateOnly?)rate.RateDate, cancellationToken);

        if (latestDate is null)
        {
            return Array.Empty<ExchangeRate>();
        }

        return await dbContext.ExchangeRates
            .Where(rate => rate.RateDate == latestDate)
            .OrderBy(rate => rate.Currency)
            .ToArrayAsync(cancellationToken);
    }

    public async Task UpsertDailyRatesAsync(IEnumerable<ExchangeRate> rates, CancellationToken cancellationToken = default)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        foreach (var rate in rates)
        {
            await dbContext.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO exchange_rates ("RateDate", "Currency", "RateToEuro", "UpdatedAtUtc")
                VALUES ({rate.RateDate}, {rate.Currency}, {rate.RateToEuro}, {DateTimeOffset.UtcNow})
                ON CONFLICT ("RateDate", "Currency")
                DO UPDATE SET
                    "RateToEuro" = EXCLUDED."RateToEuro",
                    "UpdatedAtUtc" = EXCLUDED."UpdatedAtUtc";
                """, cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
    }
}
