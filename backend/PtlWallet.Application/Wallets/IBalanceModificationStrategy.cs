using PtlWallet.Domain.Wallets;

namespace PtlWallet.Application.Wallets;

public interface IBalanceModificationStrategy
{
    BalanceOperation Operation { get; }

    void Apply(Wallet wallet, BalanceModification modification);
}

public sealed record BalanceModification(decimal WalletAmount, decimal RequestedAmount, string RequestedCurrency);
