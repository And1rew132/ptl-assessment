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

    public Task<Wallet?> GetAsync(Guid walletId, CancellationToken cancellationToken = default)
    {
        return dbContext.Wallets
            .Include(wallet => wallet.Transactions)
            .FirstOrDefaultAsync(wallet => wallet.Id == walletId, cancellationToken);
    }

    public async Task<IReadOnlyCollection<Wallet>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Wallets
            .OrderBy(wallet => wallet.CreatedAtUtc)
            .ToArrayAsync(cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
