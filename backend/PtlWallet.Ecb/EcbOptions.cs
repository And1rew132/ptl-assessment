namespace PtlWallet.Ecb;

public sealed class EcbOptions
{
    public const string SectionName = "Ecb";

    public Uri DailyRatesUrl { get; init; } = new("https://www.ecb.europa.eu/stats/eurofxref/eurofxref-daily.xml");
}
