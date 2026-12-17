using Ledger.Domain;

namespace Ledger.Application.Common.Interfaces.Persistence;

public interface ILedgerRepository
{
    Task<bool> JournalEntryExistsAsync(ReferenceType type, Guid referenceId, CancellationToken ct = default);

    Task<LedgerAccount?> GetByCodeAsync(string code, string currency, CancellationToken ct = default);

    Task<LedgerAccount?> GetWalletAccountAsync(Guid walletId, string currency, CancellationToken ct = default);

    void AddJournalEntry(JournalEntry journalEntry);
    void AddAccount(LedgerAccount ledgerAccount);
    Task SaveChangesAsync(CancellationToken ct = default);
}