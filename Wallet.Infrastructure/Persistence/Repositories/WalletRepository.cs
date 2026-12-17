using BuildingBlocks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Wallet.Application.Common.Interfaces.Persistence;
using Wallet.Domain;
using Wallet.Infrastructure.Persistence.Context;

namespace Wallet.Infrastructure.Persistence.Repositories;

public class WalletRepository : IWalletRepository
{
    private readonly WalletDbContext _db;

    public WalletRepository(WalletDbContext db)
    {
        _db = db;
    }

    public Task<bool> ExistsForUserAndCurrencyAsync(
        Guid userId,
        string currency,
        CancellationToken cancellationToken = default)
    {
        return _db.Wallets
            .AsNoTracking()
            .AnyAsync(x => x.UserId == userId && x.Currency == currency, cancellationToken);
    }

    public void Add(Domain.Wallet wallet)
    {
        _db.Wallets.Add(wallet);
    }

    public async Task SaveChangesForCreateAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex is not DbUpdateConcurrencyException && IsUniqueConstraintViolation(ex))
        {
            throw new DomainException("A wallet already exists for this user and currency.");
        }
    }

    public async Task<IReadOnlyList<Domain.Wallet>> GetByIdsOrderedForUpdateAsync(Guid firstId, Guid secondId,
        CancellationToken ct = default)
    {
        return await _db.Wallets.Where(x => x.Id == firstId || x.Id == secondId).OrderBy(x => x.Id)
            .ToListAsync(ct);
    }

    public void AddTransaction(WalletTransaction wt)
    {
        _db.WalletTransactions.Add(wt);
    }

    public async Task<Domain.Wallet?> GetByIdAsync(Guid walletId, CancellationToken ct = default)
    {
        return await _db.Wallets.FirstOrDefaultAsync(x => x.Id == walletId, ct);
    }

    public async Task<WalletTransaction?> LookupTransactionBy(WalletTransactionType type, Guid walletId,
        Guid referenceId, CancellationToken cancellationToken = default)
    {
        return await _db.WalletTransactions.FirstOrDefaultAsync(x =>
            x.Type == type && x.WalletId == walletId && x.ReferenceId == referenceId, cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken ct = default)
    {
        await _db.SaveChangesAsync(ct);
    }

    public async Task<Domain.Wallet?> GetByIdAsNoTrackingAsync(Guid walletId, CancellationToken ct = default)
    {
        return await _db.Wallets.AsNoTracking().FirstOrDefaultAsync(x => x.Id == walletId, ct);
    }

    private static bool IsUniqueConstraintViolation(DbUpdateException ex)
    {
        for (var current = ex.InnerException; current is not null; current = current.InnerException)
            if (current is SqlException sqlEx && sqlEx.Number is 2601 or 2627)
                return true;

        return false;
    }
}