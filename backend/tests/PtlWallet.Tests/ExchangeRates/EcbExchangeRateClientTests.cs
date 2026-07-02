using FluentAssertions;
using Microsoft.Extensions.Options;
using PtlWallet.Application.ExchangeRates;
using PtlWallet.Ecb;

namespace PtlWallet.Tests.ExchangeRates;

public sealed class EcbExchangeRateClientTests
{
    [Fact]
    public async Task GetDailyRatesAsync_WhenResponseHasInvalidRate_ThrowsProviderException()
    {
        using var httpClient = new HttpClient(new StubHttpMessageHandler("""
            <?xml version="1.0" encoding="UTF-8"?>
            <gesmes:Envelope xmlns:gesmes="http://www.gesmes.org/xml/2002-08-01" xmlns="http://www.ecb.int/vocabulary/2002-08-01/eurofxref">
              <Cube>
                <Cube time="2026-07-02">
                  <Cube currency="USD" rate="not-a-decimal"/>
                </Cube>
              </Cube>
            </gesmes:Envelope>
            """));
        var client = new EcbExchangeRateClient(
            httpClient,
            Options.Create(new EcbOptions { DailyRatesUrl = new Uri("https://ecb.test/rates.xml") }));

        var act = () => client.GetDailyRatesAsync();

        await act.Should().ThrowAsync<ExchangeRateProviderException>()
            .WithMessage("ECB response contained an invalid currency rate.");
    }

    [Fact]
    public async Task GetDailyRatesAsync_WhenResponseHasNonPositiveRate_ThrowsProviderException()
    {
        using var httpClient = new HttpClient(new StubHttpMessageHandler("""
            <?xml version="1.0" encoding="UTF-8"?>
            <gesmes:Envelope xmlns:gesmes="http://www.gesmes.org/xml/2002-08-01" xmlns="http://www.ecb.int/vocabulary/2002-08-01/eurofxref">
              <Cube>
                <Cube time="2026-07-02">
                  <Cube currency="USD" rate="0"/>
                </Cube>
              </Cube>
            </gesmes:Envelope>
            """));
        var client = new EcbExchangeRateClient(
            httpClient,
            Options.Create(new EcbOptions { DailyRatesUrl = new Uri("https://ecb.test/rates.xml") }));

        var act = () => client.GetDailyRatesAsync();

        await act.Should().ThrowAsync<ExchangeRateProviderException>()
            .WithMessage("ECB response contained an invalid currency rate.");
    }

    private sealed class StubHttpMessageHandler(string responseBody) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(new HttpResponseMessage
            {
                Content = new StringContent(responseBody)
            });
        }
    }
}
