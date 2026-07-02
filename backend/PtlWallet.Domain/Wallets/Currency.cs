namespace PtlWallet.Domain.Wallets;

public readonly record struct Currency
{
    public Currency(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Currency code is required.", nameof(code));
        }

        Code = code.Trim().ToUpperInvariant();

        if (Code.Length != 3)
        {
            throw new ArgumentException("Currency code must be an ISO 4217 three-letter code.", nameof(code));
        }
    }

    public string Code { get; }

    public override string ToString() => Code;
}
