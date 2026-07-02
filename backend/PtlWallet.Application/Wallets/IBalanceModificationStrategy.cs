using PtlWallet.Domain.Wallets;

namespace PtlWallet.Application.Wallets;

public interface IBalanceModificationStrategy
{
    BalanceOperation Operation { get; }

    void Apply(Wallet wallet, decimal amount);
}
