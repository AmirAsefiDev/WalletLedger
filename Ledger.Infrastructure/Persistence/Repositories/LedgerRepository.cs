using Ledger.Application.Common.Interfaces.Persistence;
using Ledger.Domain;
using Microsoft.EntityFrameworkCore;

namespace Ledger.Infrastructure.Persistence.Repositories;

public class LedgerRepository : ILedgerRepository
{
    private readonly LedgerDbContext _db;

    public LedgerRepository(LedgerDbContext db)
    {
        _db = db;
    }

    public async Task<bool> JournalEntryExistsAsync(ReferenceType type, Guid referenceId,
        CancellationToken ct = default)
    {
        return await _db.JournalEntries.AnyAsync(x => x.ReferenceType == type && x.ReferenceId == referenceId, ct);
    }

    public async Task<LedgerAccount?> GetByCodeAsync(string code, string currency, CancellationToken ct = default)
    {
        return await _db.LedgerAccounts.FirstOrDefaultAsync(x => x.Code == code && x.Currency == currency, ct);
    }

    public async Task<LedgerAccount?> GetWalletAccountAsync(Guid walletId, string currency,
        CancellationToken ct = default)
    {
        return await _db.LedgerAccounts.FirstOrDefaultAsync(
            x => x.ExternalAccountId == walletId && x.Type == AccountType.Liability && x.Currency == currency, ct);
    }

    public void AddJournalEntry(JournalEntry journalEntry)
    {
        _db.JournalEntries.Add(journalEntry);
    }

    public void AddAccount(LedgerAccount ledgerAccount)
    {
        _db.LedgerAccounts.Add(ledgerAccount);
    }

    public async Task SaveChangesAsync(CancellationToken ct = default)
    {
        await _db.SaveChangesAsync(ct);
    }
}