using BuildingBlocks;
using Ledger.Domain.Common;

namespace Ledger.Domain;

public class JournalLineItem
{
    public Guid Id { get; private set; }
    public Guid JournalEntryId { get; private set; }
    public Guid LedgerAccountId { get; private set; }
    public long AmountMinor { get; private set; }
    public string Currency { get; private set; } = string.Empty;
    public EntryDirection Direction { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private JournalLineItem()
    {
    }

    internal JournalLineItem(Guid journalEntryId, Guid ledgerAccountId, long amountMinor, string currency,
        EntryDirection direction)
    {
        JournalEntryId = journalEntryId;
        LedgerAccountId = ledgerAccountId;
        AmountMinor = amountMinor;
        Currency = currency;
        Direction = direction;
        CreatedAt = DateTimeOffset.UtcNow;
        Id = Guid.NewGuid();
    }
}