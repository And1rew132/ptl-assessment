using FluentAssertions;
using PtlWallet.Domain.ExchangeRates;

namespace PtlWallet.Tests.Wallets;

public sealed class ExchangeRateSnapshotTests
{
    [Fact]
    public void Convert_UsesEuroAsBaseCurrency()
    {
        var snapshot = new ExchangeRateSnapshot(
            new DateOnly(2026, 7, 2),
            new Dictionary<string, decimal>
            {
                ["USD"] = 1.2m,
                ["GBP"] = 0.8m
            });

        var converted = snapshot.Convert(120m, "USD", "GBP");

        converted.Should().Be(80m);
    }

    [Fact]
    public void Convert_SupportsEuroWithoutStoredRate()
    {
        var snapshot = new ExchangeRateSnapshot(
            new DateOnly(2026, 7, 2),
            new Dictionary<string, decimal>
            {
                ["USD"] = 1.2m
            });

        var converted = snapshot.Convert(100m, "EUR", "USD");

        converted.Should().Be(120m);
    }
}
