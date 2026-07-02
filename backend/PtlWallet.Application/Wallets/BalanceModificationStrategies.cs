using PtlWallet.Domain.Wallets;

namespace PtlWallet.Application.Wallets;

public sealed class AddFundsStrategy : IBalanceModificationStrategy
{
    public BalanceOperation Operation => BalanceOperation.AddFunds;

    public void Apply(Wallet wallet, BalanceModification modification) =>
        wallet.Add(modification.WalletAmount, modification.RequestedAmount, modification.RequestedCurrency);
}

public sealed class SubtractFundsStrategy : IBalanceModificationStrategy
{
    public BalanceOperation Operation => BalanceOperation.SubtractFunds;

    public void Apply(Wallet wallet, BalanceModification modification) =>
        wallet.Subtract(modification.WalletAmount, modification.RequestedAmount, modification.RequestedCurrency);
}

public sealed class ForceSubtractFundsStrategy : IBalanceModificationStrategy
{
    public BalanceOperation Operation => BalanceOperation.ForceSubtractFunds;

    public void Apply(Wallet wallet, BalanceModification modification) =>
        wallet.ForceSubtract(modification.WalletAmount, modification.RequestedAmount, modification.RequestedCurrency);
}
