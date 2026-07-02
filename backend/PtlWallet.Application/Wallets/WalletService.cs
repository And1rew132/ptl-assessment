using PtlWallet.Application.Abstractions;
using PtlWallet.Domain.Wallets;

namespace PtlWallet.Application.Wallets;

public sealed class WalletService(
    IWalletRepository walletRepository,
    IExchangeRateRepository exchangeRateRepository,
    IEnumerable<IBalanceModificationStrategy> strategies)
{
    private readonly IReadOnlyDictionary<BalanceOperation, IBalanceModificationStrategy> _strategies =
        strategies.ToDictionary(strategy => strategy.Operation);

    public async Task<WalletResponse> CreateAsync(CreateWalletRequest request, CancellationToken cancellationToken = default)
    {
        var wallet = new Wallet(request.InitialBalance, new Currency(request.Currency));
        await walletRepository.AddAsync(wallet, cancellationToken);
        await walletRepository.AddTransactionAsync(WalletTransaction.InitialBalance(wallet), cancellationToken);
        await walletRepository.SaveChangesAsync(cancellationToken);

        return ToResponse(wallet);
    }

    public async Task<IReadOnlyCollection<WalletResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var wallets = await walletRepository.GetAllAsync(cancellationToken);
        return wallets.Select(ToResponse).ToArray();
    }

    public async Task<WalletBalanceResponse> GetBalanceAsync(
        Guid walletId,
        string? currency,
        CancellationToken cancellationToken = default)
    {
        var wallet = await GetRequiredWalletAsync(walletId, cancellationToken);
        var targetCurrency = string.IsNullOrWhiteSpace(currency)
            ? wallet.Currency
            : new Currency(currency).Code;

        var balance = targetCurrency == wallet.Currency
            ? wallet.Balance
            : (await exchangeRateRepository.GetLatestSnapshotAsync(cancellationToken))
                .Convert(wallet.Balance, wallet.Currency, targetCurrency);

        return new WalletBalanceResponse(wallet.Id, targetCurrency, balance, wallet.Currency, wallet.Balance);
    }

    public async Task<WalletResponse> ModifyBalanceAsync(
        Guid walletId,
        ModifyWalletBalanceRequest request,
        CancellationToken cancellationToken = default)
    {
        var wallet = await GetRequiredWalletAsync(walletId, cancellationToken);
        var incomingCurrency = new Currency(request.Currency).Code;
        var amountInWalletCurrency = incomingCurrency == wallet.Currency
            ? Money.Round(request.Amount)
            : (await exchangeRateRepository.GetLatestSnapshotAsync(cancellationToken))
                .Convert(request.Amount, incomingCurrency, wallet.Currency);

        if (!_strategies.TryGetValue(request.Operation, out var strategy))
        {
            throw new ArgumentOutOfRangeException(nameof(request.Operation), "Unsupported balance operation.");
        }

        var modification = new BalanceModification(amountInWalletCurrency, request.Amount, incomingCurrency);
        strategy.Apply(wallet, modification);
        await walletRepository.AddTransactionAsync(
            WalletTransaction.BalanceModification(
                wallet,
                ToTransactionType(request.Operation),
                modification.RequestedAmount,
                modification.RequestedCurrency,
                modification.WalletAmount),
            cancellationToken);
        await walletRepository.SaveChangesAsync(cancellationToken);

        return ToResponse(wallet);
    }

    public async Task<IReadOnlyCollection<WalletTransactionResponse>> GetTransactionsAsync(
        Guid walletId,
        CancellationToken cancellationToken = default)
    {
        var wallet = await GetRequiredWalletAsync(walletId, cancellationToken);
        var transactions = await walletRepository.GetTransactionsAsync(walletId, cancellationToken);

        return transactions
            .OrderByDescending(transaction => transaction.CreatedAtUtc)
            .Select(transaction => new WalletTransactionResponse(
                transaction.Id,
                transaction.Type,
                transaction.Amount,
                transaction.Currency,
                transaction.WalletAmount,
                wallet.Currency,
                transaction.BalanceAfter,
                transaction.CreatedAtUtc))
            .ToArray();
    }

    private async Task<Wallet> GetRequiredWalletAsync(Guid walletId, CancellationToken cancellationToken)
    {
        return await walletRepository.GetAsync(walletId, cancellationToken)
            ?? throw new WalletNotFoundException(walletId);
    }

    private static WalletResponse ToResponse(Wallet wallet) => new(wallet.Id, wallet.Currency, wallet.Balance);

    private static WalletTransactionType ToTransactionType(BalanceOperation operation)
    {
        return operation switch
        {
            BalanceOperation.AddFunds => WalletTransactionType.AddFunds,
            BalanceOperation.SubtractFunds => WalletTransactionType.SubtractFunds,
            BalanceOperation.ForceSubtractFunds => WalletTransactionType.ForceSubtractFunds,
            _ => throw new ArgumentOutOfRangeException(nameof(operation), "Unsupported balance operation.")
        };
    }
}
