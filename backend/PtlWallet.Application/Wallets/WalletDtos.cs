using PtlWallet.Domain.Wallets;

namespace PtlWallet.Application.Wallets;

public sealed record CreateWalletRequest(decimal InitialBalance, string Currency);

public sealed record WalletResponse(Guid Id, string Currency, decimal Balance);

public sealed record WalletBalanceResponse(Guid Id, string Currency, decimal Balance, string NativeCurrency, decimal NativeBalance);

public sealed record ModifyWalletBalanceRequest(decimal Amount, string Currency, BalanceOperation Operation);
