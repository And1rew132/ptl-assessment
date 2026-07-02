using FluentAssertions;
using PtlWallet.Domain.ExchangeRates;

namespace PtlWallet.Tests.ExchangeRates;

public sealed class ExchangeRateTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_WhenRateIsNotPositive_Throws(decimal rateToEuro)
    {
        var act = () => new ExchangeRate(new DateOnly(2026, 7, 2), "USD", rateToEuro);

        act.Should().Throw<ArgumentOutOfRangeException>()
            .WithMessage("Exchange rate must be greater than zero. (Parameter 'rateToEuro')");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Update_WhenRateIsNotPositive_Throws(decimal rateToEuro)
    {
        var exchangeRate = new ExchangeRate(new DateOnly(2026, 7, 2), "USD", 1.17m);

        var act = () => exchangeRate.Update(rateToEuro);

        act.Should().Throw<ArgumentOutOfRangeException>()
            .WithMessage("Exchange rate must be greater than zero. (Parameter 'rateToEuro')");
        exchangeRate.RateToEuro.Should().Be(1.17m);
    }
}
