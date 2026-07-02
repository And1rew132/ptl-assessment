using PtlWallet.Domain.Wallets;

namespace PtlWallet.Application.Wallets;

public sealed class AddFundsStrategy : IBalanceModificationStrategy
{
    public BalanceOperation Operation => BalanceOperation.AddFunds;

    public void Apply(Wallet wallet, decimal amount) => wallet.Add(amount);
}

public sealed class SubtractFundsStrategy : IBalanceModificationStrategy
{
    public BalanceOperation Operation => BalanceOperation.SubtractFunds;

    public void Apply(Wallet wallet, decimal amount) => wallet.Subtract(amount);
}

public sealed class ForceSubtractFundsStrategy : IBalanceModificationStrategy
{
    public BalanceOperation Operation => BalanceOperation.ForceSubtractFunds;

    public void Apply(Wallet wallet, decimal amount) => wallet.ForceSubtract(amount);
}
