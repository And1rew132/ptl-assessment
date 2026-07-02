namespace PtlWallet.Domain.Wallets;

public static class Money
{
    public static decimal Round(decimal amount) => decimal.Round(amount, 4, MidpointRounding.AwayFromZero);
}
