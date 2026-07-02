using FluentAssertions;
using PtlWallet.Domain.Wallets;

namespace PtlWallet.Tests.Wallets;

public sealed class WalletTests
{
    [Fact]
    public void Subtract_WhenFundsAreInsufficient_Throws()
    {
        var wallet = new Wallet(25m, new Currency("EUR"));

        var act = () => wallet.Subtract(30m);

        act.Should().Throw<InsufficientFundsException>()
            .WithMessage("Wallet has insufficient funds.");
    }

    [Fact]
    public void ForceSubtract_AllowsNegativeBalance()
    {
        var wallet = new Wallet(25m, new Currency("EUR"));

        wallet.ForceSubtract(30m);

        wallet.Balance.Should().Be(-5m);
    }

    [Fact]
    public void InitialBalanceTransaction_CapturesWalletState()
    {
        var wallet = new Wallet(25m, new Currency("EUR"));

        WalletTransaction.InitialBalance(wallet).Should().BeEquivalentTo(new
        {
            WalletId = wallet.Id,
            Type = WalletTransactionType.InitialBalance,
            Amount = 25m,
            Currency = "EUR",
            WalletAmount = 25m,
            BalanceAfter = 25m
        });
    }
}
