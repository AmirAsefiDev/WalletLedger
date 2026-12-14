namespace Wallet.Application.Common.Interfaces.Persistence;

public interface IWalletRepository
{
    Task<bool> ExistsForUserAndCurrencyAsync(Guid userId, string currency,
        CancellationToken cancellationToken = default);

    void Add(Domain.Wallet wallet);
    Task SaveChangesForCreateAsync(CancellationToken cancellationToken = default);
}