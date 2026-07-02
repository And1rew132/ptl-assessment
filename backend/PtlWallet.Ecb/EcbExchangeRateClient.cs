using System.Globalization;
using System.Xml.Linq;
using Microsoft.Extensions.Options;
using PtlWallet.Application.Abstractions;
using PtlWallet.Application.ExchangeRates;

namespace PtlWallet.Ecb;

public sealed class EcbExchangeRateClient(HttpClient httpClient, IOptions<EcbOptions> options) : IExchangeRateProvider
{
    private static readonly XNamespace Gesmes = "http://www.gesmes.org/xml/2002-08-01";
    private static readonly XNamespace EuroFxRef = "http://www.ecb.int/vocabulary/2002-08-01/eurofxref";

    public async Task<IReadOnlyCollection<ExchangeRateQuote>> GetDailyRatesAsync(CancellationToken cancellationToken = default)
    {
        XDocument document;

        try
        {
            using var stream = await httpClient.GetStreamAsync(options.Value.DailyRatesUrl, cancellationToken);
            document = await XDocument.LoadAsync(stream, LoadOptions.None, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            throw new ExchangeRateProviderException("ECB exchange-rate response could not be loaded.", exception);
        }

        var timeCube = document
            .Element(Gesmes + "Envelope")
            ?.Element(EuroFxRef + "Cube")
            ?.Element(EuroFxRef + "Cube");

        if (timeCube?.Attribute("time")?.Value is not { } dateText ||
            !DateOnly.TryParseExact(dateText, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var rateDate))
        {
            throw new ExchangeRateProviderException("ECB response did not contain a valid rate date.");
        }

        return timeCube
            .Elements(EuroFxRef + "Cube")
            .Select(cube =>
            {
                var currency = cube.Attribute("currency")?.Value;
                var rateText = cube.Attribute("rate")?.Value;

                if (currency is null ||
                    !decimal.TryParse(rateText, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var rate) ||
                    rate <= 0)
                {
                    throw new ExchangeRateProviderException("ECB response contained an invalid currency rate.");
                }

                return new ExchangeRateQuote(rateDate, currency.ToUpperInvariant(), rate);
            })
            .ToArray();
    }
}
