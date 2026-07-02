using Microsoft.EntityFrameworkCore;
using PtlWallet.Application.Abstractions;
using PtlWallet.Domain.Wallets;

namespace PtlWallet.Infrastructure.Persistence;

public sealed class WalletRepository(WalletDbContext dbContext) : IWalletRepository
{
    public async Task<Wallet> AddAsync(Wallet wallet, CancellationToken cancellationToken = default)
    {
        await dbContext.Wallets.AddAsync(wallet, cancellationToken);
        return wallet;
    }

    public async Task AddTransactionAsync(WalletTransaction transaction, CancellationToken cancellationToken = default)
    {
        await dbContext.WalletTransactions.AddAsync(transaction, cancellationToken);
    }

    public Task<Wallet?> GetAsync(Guid walletId, CancellationToken cancellationToken = default)
    {
        return dbContext.Wallets
            .FirstOrDefaultAsync(wallet => wallet.Id == walletId, cancellationToken);
    }

    public async Task<IReadOnlyCollection<Wallet>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Wallets
            .OrderBy(wallet => wallet.CreatedAtUtc)
            .ToArrayAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<WalletTransaction>> GetTransactionsAsync(
        Guid walletId,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.WalletTransactions
            .Where(transaction => transaction.WalletId == walletId)
            .OrderByDescending(transaction => transaction.CreatedAtUtc)
            .ToArrayAsync(cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
