namespace PtlWallet.Domain.Wallets;

public enum WalletTransactionType
{
    InitialBalance = 1,
    AddFunds = 2,
    SubtractFunds = 3,
    ForceSubtractFunds = 4
}
