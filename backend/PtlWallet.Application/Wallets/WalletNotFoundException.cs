namespace PtlWallet.Application.Wallets;

public sealed class WalletNotFoundException(Guid walletId) : KeyNotFoundException($"Wallet {walletId} was not found.")
{
    public Guid WalletId { get; } = walletId;
}
