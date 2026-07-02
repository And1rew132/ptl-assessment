namespace PtlWallet.Domain.Wallets;

public sealed class InsufficientFundsException() : InvalidOperationException("Wallet has insufficient funds.");
