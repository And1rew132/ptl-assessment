using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PtlWallet.Application.Abstractions;
using PtlWallet.Application.ExchangeRates;
using PtlWallet.Domain.ExchangeRates;
using PtlWallet.Domain.Wallets;

namespace PtlWallet.Tests.Api;

public sealed class ProblemDetailsTests
{
    [Fact]
    public async Task GetWalletBalance_WhenWalletDoesNotExist_ReturnsProblemDetails()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();
        var walletId = Guid.NewGuid();

        var response = await client.GetAsync($"/api/wallets/{walletId}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/problem+json");
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Title.Should().Be("Resource not found");
        problem.Status.Should().Be((int)HttpStatusCode.NotFound);
        problem.Detail.Should().Be($"Wallet {walletId} was not found.");
    }

    [Fact]
    public async Task ModifyWalletBalance_WhenFundsAreInsufficient_ReturnsProblemDetails()
    {
        var wallet = new Wallet(10m, new Currency("EUR"));
        await using var factory = CreateFactory(wallet);
        using var client = factory.CreateClient();

        var response = await client.PostAsync(
            $"/api/wallets/{wallet.Id}/modifybalance?amount=25&currency=EUR&operation=SubtractFunds",
            content: null);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Title.Should().Be("Insufficient funds");
        problem.Status.Should().Be((int)HttpStatusCode.Conflict);
        problem.Detail.Should().Be("Wallet has insufficient funds.");
    }

    [Fact]
    public async Task ModifyWalletBalance_WhenExchangeRateIsMissing_ReturnsProblemDetails()
    {
        var wallet = new Wallet(10m, new Currency("EUR"));
        await using var factory = CreateFactory(wallet);
        using var client = factory.CreateClient();

        var response = await client.PostAsync(
            $"/api/wallets/{wallet.Id}/modifybalance?amount=25&currency=USD&operation=AddFunds",
            content: null);

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Title.Should().Be("Exchange rate unavailable");
        problem.Status.Should().Be((int)HttpStatusCode.UnprocessableEntity);
        problem.Detail.Should().Be("No exchange rate available for USD on 2026-07-02.");
    }

    [Fact]
    public async Task CreateWallet_WhenCurrencyIsInvalid_ReturnsProblemDetails()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/wallets",
            new { InitialBalance = 10m, Currency = "EURO" });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Title.Should().Be("Invalid request");
        problem.Status.Should().Be((int)HttpStatusCode.BadRequest);
        problem.Detail.Should().Be("Currency code must be an ISO 4217 three-letter code. (Parameter 'code')");
    }

    [Fact]
    public async Task ImportExchangeRates_WhenProviderHasNoRates_ReturnsProblemDetails()
    {
        await using var factory = CreateFactory(
            exchangeRateProvider: new EmptyExchangeRateProvider());
        using var client = factory.CreateClient();

        var response = await client.PostAsync("/api/exchange-rates/import", content: null);

        response.StatusCode.Should().Be(HttpStatusCode.FailedDependency);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Title.Should().Be("Exchange rates unavailable");
        problem.Status.Should().Be((int)HttpStatusCode.FailedDependency);
        problem.Detail.Should().Be("No exchange rates have been imported yet.");
    }

    [Fact]
    public async Task ImportExchangeRates_WhenProviderFails_ReturnsProblemDetails()
    {
        await using var factory = CreateFactory(
            exchangeRateProvider: new UnavailableExchangeRateProvider());
        using var client = factory.CreateClient();

        var response = await client.PostAsync("/api/exchange-rates/import", content: null);

        response.StatusCode.Should().Be(HttpStatusCode.FailedDependency);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Title.Should().Be("Exchange rates unavailable");
        problem.Status.Should().Be((int)HttpStatusCode.FailedDependency);
        problem.Detail.Should().Be("No exchange rates have been imported yet.");
    }

    [Fact]
    public async Task ImportExchangeRates_WhenProviderResponseIsInvalid_ReturnsProblemDetails()
    {
        await using var factory = CreateFactory(
            exchangeRateProvider: new InvalidResponseExchangeRateProvider());
        using var client = factory.CreateClient();

        var response = await client.PostAsync("/api/exchange-rates/import", content: null);

        response.StatusCode.Should().Be(HttpStatusCode.FailedDependency);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Title.Should().Be("Exchange rate provider failed");
        problem.Status.Should().Be((int)HttpStatusCode.FailedDependency);
        problem.Detail.Should().Be("ECB response contained an invalid currency rate.");
    }

    [Fact]
    public async Task JobsDashboard_WhenDashboardFlagIsDisabled_IsNotExposed()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/jobs");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    private static WebApplicationFactory<Program> CreateFactory(
        params Wallet[] wallets)
    {
        return CreateFactory(exchangeRateProvider: null, wallets);
    }

    private static WebApplicationFactory<Program> CreateFactory(
        IExchangeRateProvider? exchangeRateProvider = null,
        params Wallet[] wallets)
    {
        return new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Development");
                builder.UseSetting("ConnectionStrings:WalletDb", "Host=localhost;Port=5433;Database=ptl_wallet;Username=ptl;Password=ptl_dev_password");
                builder.UseSetting("Jobs:RunWorkerInApi", "false");
                builder.UseSetting("Jobs:ExposeDashboard", "false");
                builder.UseSetting("Jobs:RegisterRecurringJobs", "false");
                builder.UseSetting("Database:ApplyMigrationsOnStartup", "false");

                builder.ConfigureTestServices(services =>
                {
                    services.RemoveAll<IWalletRepository>();
                    services.RemoveAll<IExchangeRateRepository>();
                    services.AddScoped<IWalletRepository>(_ => new TestWalletRepository(wallets));
                    services.AddScoped<IExchangeRateRepository, EmptyExchangeRateRepository>();

                    if (exchangeRateProvider is not null)
                    {
                        services.RemoveAll<IExchangeRateProvider>();
                        services.AddScoped<IExchangeRateProvider>(_ => exchangeRateProvider);
                    }
                });
            });
    }

    private sealed class TestWalletRepository(params Wallet[] wallets) : IWalletRepository
    {
        private readonly Dictionary<Guid, Wallet> _wallets = wallets.ToDictionary(wallet => wallet.Id);

        public Task<Wallet> AddAsync(Wallet wallet, CancellationToken cancellationToken = default)
        {
            _wallets.Add(wallet.Id, wallet);
            return Task.FromResult(wallet);
        }

        public Task AddTransactionAsync(WalletTransaction transaction, CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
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

        public Task<IReadOnlyCollection<WalletTransaction>> GetTransactionsAsync(
            Guid walletId,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyCollection<WalletTransaction>>(Array.Empty<WalletTransaction>());
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }
    }

    private sealed class EmptyExchangeRateRepository : IExchangeRateRepository
    {
        public Task<ExchangeRateSnapshot> GetLatestSnapshotAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new ExchangeRateSnapshot(new DateOnly(2026, 7, 2), new Dictionary<string, decimal>()));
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

    private sealed class UnavailableExchangeRateProvider : IExchangeRateProvider
    {
        public Task<IReadOnlyCollection<ExchangeRateQuote>> GetDailyRatesAsync(
            CancellationToken cancellationToken = default)
        {
            throw new ExchangeRatesUnavailableException();
        }
    }

    private sealed class EmptyExchangeRateProvider : IExchangeRateProvider
    {
        public Task<IReadOnlyCollection<ExchangeRateQuote>> GetDailyRatesAsync(
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyCollection<ExchangeRateQuote>>(Array.Empty<ExchangeRateQuote>());
        }
    }

    private sealed class InvalidResponseExchangeRateProvider : IExchangeRateProvider
    {
        public Task<IReadOnlyCollection<ExchangeRateQuote>> GetDailyRatesAsync(
            CancellationToken cancellationToken = default)
        {
            throw new ExchangeRateProviderException("ECB response contained an invalid currency rate.");
        }
    }
}
