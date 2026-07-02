using PtlWallet.Domain.Wallets;

namespace PtlWallet.Application.Abstractions;

public interface IWalletRepository
{
    Task<Wallet> AddAsync(Wallet wallet, CancellationToken cancellationToken = default);

    Task AddTransactionAsync(WalletTransaction transaction, CancellationToken cancellationToken = default);

    Task<Wallet?> GetAsync(Guid walletId, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<Wallet>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<WalletTransaction>> GetTransactionsAsync(Guid walletId, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
