using BuildingBlocks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Wallet.Application.Common.Interfaces.Persistence;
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

    private static bool IsUniqueConstraintViolation(DbUpdateException ex)
    {
        for (var current = ex.InnerException; current is not null; current = current.InnerException)
            if (current is SqlException sqlEx && sqlEx.Number is 2601 or 2627)
                return true;

        return false;
    }
}