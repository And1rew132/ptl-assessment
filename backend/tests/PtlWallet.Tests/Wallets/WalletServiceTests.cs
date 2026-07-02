using FluentAssertions;
using PtlWallet.Application.Abstractions;
using PtlWallet.Application.Wallets;
using PtlWallet.Domain.ExchangeRates;
using PtlWallet.Domain.Wallets;

namespace PtlWallet.Tests.Wallets;

public sealed class WalletServiceTests
{
    [Fact]
    public async Task GetBalanceAsync_WhenWalletIsMissing_ThrowsWalletNotFoundException()
    {
        var walletId = Guid.NewGuid();
        var service = CreateService(new InMemoryWalletRepository());

        var act = () => service.GetBalanceAsync(walletId, null);

        await act.Should().ThrowAsync<WalletNotFoundException>()
            .WithMessage($"Wallet {walletId} was not found.");
    }

    [Theory]
    [InlineData(BalanceOperation.AddFunds)]
    [InlineData(BalanceOperation.SubtractFunds)]
    [InlineData(BalanceOperation.ForceSubtractFunds)]
    public async Task ModifyBalanceAsync_DispatchesToMatchingStrategy(BalanceOperation operation)
    {
        var wallet = new Wallet(100m, new Currency("EUR"));
        var walletRepository = new InMemoryWalletRepository(wallet);
        var strategies = Enum.GetValues<BalanceOperation>()
            .Select(value => new RecordingStrategy(value))
            .ToArray();
        var service = CreateService(walletRepository, strategies: strategies);

        await service.ModifyBalanceAsync(
            wallet.Id,
            new ModifyWalletBalanceRequest(25m, "EUR", operation));

        var selectedStrategy = strategies.Single(strategy => strategy.Operation == operation);
        selectedStrategy.AppliedAmount.Should().Be(25m);
        strategies.Where(strategy => strategy.Operation != operation)
            .Select(strategy => strategy.AppliedAmount)
            .Should().OnlyContain(amount => !amount.HasValue);
        walletRepository.SaveChangesCount.Should().Be(1);
    }

    [Theory]
    [InlineData(BalanceOperation.AddFunds, 125)]
    [InlineData(BalanceOperation.SubtractFunds, 75)]
    [InlineData(BalanceOperation.ForceSubtractFunds, 75)]
    public async Task ModifyBalanceAsync_UsesBuiltInStrategies(BalanceOperation operation, decimal expectedBalance)
    {
        var wallet = new Wallet(100m, new Currency("EUR"));
        var walletRepository = new InMemoryWalletRepository(wallet);
        var service = CreateService(walletRepository);

        var response = await service.ModifyBalanceAsync(
            wallet.Id,
            new ModifyWalletBalanceRequest(25m, "EUR", operation));

        response.Balance.Should().Be(expectedBalance);
        wallet.Balance.Should().Be(expectedBalance);
        walletRepository.SaveChangesCount.Should().Be(1);
    }

    [Fact]
    public async Task ModifyBalanceAsync_ForceSubtractFunds_AllowsNegativeBalance()
    {
        var wallet = new Wallet(10m, new Currency("EUR"));
        var walletRepository = new InMemoryWalletRepository(wallet);
        var service = CreateService(walletRepository);

        var response = await service.ModifyBalanceAsync(
            wallet.Id,
            new ModifyWalletBalanceRequest(25m, "EUR", BalanceOperation.ForceSubtractFunds));

        response.Balance.Should().Be(-15m);
        walletRepository.SaveChangesCount.Should().Be(1);
    }

    [Fact]
    public async Task ModifyBalanceAsync_ConvertsIncomingAmountToWalletCurrencyBeforeApplyingStrategy()
    {
        var wallet = new Wallet(100m, new Currency("EUR"));
        var walletRepository = new InMemoryWalletRepository(wallet);
        var exchangeRateRepository = new FakeExchangeRateRepository(
            new ExchangeRateSnapshot(
                new DateOnly(2026, 7, 2),
                new Dictionary<string, decimal> { ["USD"] = 1.25m }));
        var service = CreateService(walletRepository, exchangeRateRepository);

        var response = await service.ModifyBalanceAsync(
            wallet.Id,
            new ModifyWalletBalanceRequest(12.50m, "USD", BalanceOperation.AddFunds));

        response.Balance.Should().Be(110m);
        wallet.Balance.Should().Be(110m);
        exchangeRateRepository.GetLatestSnapshotCount.Should().Be(1);
        walletRepository.SaveChangesCount.Should().Be(1);
    }

    [Fact]
    public async Task ModifyBalanceAsync_WhenExchangeRateIsMissing_ThrowsAndDoesNotSave()
    {
        var wallet = new Wallet(100m, new Currency("EUR"));
        var walletRepository = new InMemoryWalletRepository(wallet);
        var exchangeRateRepository = new FakeExchangeRateRepository(
            new ExchangeRateSnapshot(new DateOnly(2026, 7, 2), new Dictionary<string, decimal>()));
        var service = CreateService(walletRepository, exchangeRateRepository);

        var act = () => service.ModifyBalanceAsync(
            wallet.Id,
            new ModifyWalletBalanceRequest(12.50m, "USD", BalanceOperation.AddFunds));

        await act.Should().ThrowAsync<MissingExchangeRateException>()
            .WithMessage("No exchange rate available for USD on 2026-07-02.");
        wallet.Balance.Should().Be(100m);
        walletRepository.SaveChangesCount.Should().Be(0);
    }

    private static WalletService CreateService(
        InMemoryWalletRepository walletRepository,
        IExchangeRateRepository? exchangeRateRepository = null,
        IEnumerable<IBalanceModificationStrategy>? strategies = null)
    {
        return new WalletService(
            walletRepository,
            exchangeRateRepository ?? new FakeExchangeRateRepository(),
            strategies ?? new IBalanceModificationStrategy[]
            {
                new AddFundsStrategy(),
                new SubtractFundsStrategy(),
                new ForceSubtractFundsStrategy()
            });
    }

    private sealed class InMemoryWalletRepository(params Wallet[] wallets) : IWalletRepository
    {
        private readonly Dictionary<Guid, Wallet> _wallets = wallets.ToDictionary(wallet => wallet.Id);

        public int SaveChangesCount { get; private set; }

        public Task<Wallet> AddAsync(Wallet wallet, CancellationToken cancellationToken = default)
        {
            _wallets.Add(wallet.Id, wallet);
            return Task.FromResult(wallet);
        }

        public Task<Wallet?> GetAsync(Guid walletId, CancellationToken cancellationToken = default)
        {
            _wallets.TryGetValue(walletId, out var wallet);
            return Task.FromResult(wallet);
        }

        public Task<IReadOnlyCollection<Wallet>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyCollection<Wallet>>(_wallets.Values.ToArray());
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveChangesCount++;
            return Task.CompletedTask;
        }
    }

    private sealed class FakeExchangeRateRepository(ExchangeRateSnapshot? snapshot = null) : IExchangeRateRepository
    {
        private readonly ExchangeRateSnapshot _snapshot = snapshot
            ?? new ExchangeRateSnapshot(new DateOnly(2026, 7, 2), new Dictionary<string, decimal>());

        public int GetLatestSnapshotCount { get; private set; }

        public Task<ExchangeRateSnapshot> GetLatestSnapshotAsync(CancellationToken cancellationToken = default)
        {
            GetLatestSnapshotCount++;
            return Task.FromResult(_snapshot);
        }

        public Task<IReadOnlyCollection<ExchangeRate>> GetLatestRatesAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyCollection<ExchangeRate>>(Array.Empty<ExchangeRate>());
        }

        public Task UpsertDailyRatesAsync(IEnumerable<ExchangeRate> rates, CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }
    }

    private sealed class RecordingStrategy(BalanceOperation operation) : IBalanceModificationStrategy
    {
        public BalanceOperation Operation { get; } = operation;

        public decimal? AppliedAmount { get; private set; }

        public void Apply(Wallet wallet, decimal amount)
        {
            AppliedAmount = amount;
        }
    }
}
