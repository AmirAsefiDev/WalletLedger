using Wallet.Domain;

namespace Wallet.Application.Common.Interfaces.Persistence;

public interface IWalletRepository
{
    Task<bool> ExistsForUserAndCurrencyAsync(Guid userId, string currency,
        CancellationToken cancellationToken = default);

    void Add(Domain.Wallet wallet);
    Task SaveChangesForCreateAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Domain.Wallet>> GetByIdsOrderedForUpdateAsync(Guid firstId, Guid secondId,
        CancellationToken ct = default);

    void AddTransaction(WalletTransaction wt);
    Task<Domain.Wallet?> GetByIdAsNoTrackingAsync(Guid walletId, CancellationToken ct = default);
    Task<Domain.Wallet?> GetByIdAsync(Guid walletId, CancellationToken ct = default);

    Task<WalletTransaction?> LookupTransactionBy(WalletTransactionType type, Guid walletId, Guid referenceId,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken ct = default);
}