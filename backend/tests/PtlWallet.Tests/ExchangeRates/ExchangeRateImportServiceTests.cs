using FluentAssertions;
using PtlWallet.Application.Abstractions;
using PtlWallet.Application.ExchangeRates;
using PtlWallet.Domain.ExchangeRates;

namespace PtlWallet.Tests.ExchangeRates;

public sealed class ExchangeRateImportServiceTests
{
    [Fact]
    public async Task ImportLatestAsync_WhenProviderReturnsNoRates_ThrowsAndDoesNotPersist()
    {
        var repository = new RecordingExchangeRateRepository();
        var service = new ExchangeRateImportService(new EmptyExchangeRateProvider(), repository);

        var act = () => service.ImportLatestAsync();

        await act.Should().ThrowAsync<ExchangeRatesUnavailableException>()
            .WithMessage("No exchange rates have been imported yet.");
        repository.UpsertCount.Should().Be(0);
    }

    [Fact]
    public async Task ImportLatestAsync_WhenProviderReturnsRates_PersistsRates()
    {
        var repository = new RecordingExchangeRateRepository();
        var service = new ExchangeRateImportService(
            new StaticExchangeRateProvider(
                new ExchangeRateQuote(new DateOnly(2026, 7, 2), "USD", 1.17m),
                new ExchangeRateQuote(new DateOnly(2026, 7, 2), "GBP", 0.86m)),
            repository);

        await service.ImportLatestAsync();

        repository.UpsertCount.Should().Be(1);
        repository.UpsertedRates.Should().BeEquivalentTo(
            new[]
            {
                new { RateDate = new DateOnly(2026, 7, 2), Currency = "USD", RateToEuro = 1.17m },
                new { RateDate = new DateOnly(2026, 7, 2), Currency = "GBP", RateToEuro = 0.86m }
            });
    }

    [Fact]
    public async Task ImportLatestAsync_WhenProviderReturnsInvalidRate_ThrowsProviderExceptionAndDoesNotPersist()
    {
        var repository = new RecordingExchangeRateRepository();
        var service = new ExchangeRateImportService(
            new StaticExchangeRateProvider(new ExchangeRateQuote(new DateOnly(2026, 7, 2), "USD", 0m)),
            repository);

        var act = () => service.ImportLatestAsync();

        await act.Should().ThrowAsync<ExchangeRateProviderException>()
            .WithMessage("Exchange-rate provider returned invalid rate data.");
        repository.UpsertCount.Should().Be(0);
    }

    private sealed class EmptyExchangeRateProvider : IExchangeRateProvider
    {
        public Task<IReadOnlyCollection<ExchangeRateQuote>> GetDailyRatesAsync(
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyCollection<ExchangeRateQuote>>(Array.Empty<ExchangeRateQuote>());
        }
    }

    private sealed class StaticExchangeRateProvider(params ExchangeRateQuote[] quotes) : IExchangeRateProvider
    {
        public Task<IReadOnlyCollection<ExchangeRateQuote>> GetDailyRatesAsync(
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyCollection<ExchangeRateQuote>>(quotes);
        }
    }

    private sealed class RecordingExchangeRateRepository : IExchangeRateRepository
    {
        public int UpsertCount { get; private set; }

        public IReadOnlyCollection<ExchangeRate> UpsertedRates { get; private set; } = Array.Empty<ExchangeRate>();

        public Task<ExchangeRateSnapshot> GetLatestSnapshotAsync(CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }

        public Task<IReadOnlyCollection<ExchangeRate>> GetLatestRatesAsync(CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }

        public Task UpsertDailyRatesAsync(IEnumerable<ExchangeRate> rates, CancellationToken cancellationToken = default)
        {
            UpsertCount++;
            UpsertedRates = rates.ToArray();
            return Task.CompletedTask;
        }
    }
}
