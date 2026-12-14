using Ledger.Domain;

namespace Ledger.Application.Features.GetWalletEntries;

public sealed record WalletLedgerEntryDto
{
    public Guid LineItemId { get; init; }
    public Guid JournalEntryId { get; init; }
    public Guid LedgerAccountId { get; init; }
    public string AccountCode { get; init; } = string.Empty;
    public ReferenceType ReferenceType { get; init; }
    public Guid ReferenceId { get; init; }
    public Guid CorrelationId { get; init; }
    public string Description { get; init; } = string.Empty;
    public EntryDirection Direction { get; init; }
    public long AmountMinor { get; init; }
    public string Currency { get; init; } = string.Empty;
    public DateTimeOffset PostedAt { get; init; }
}