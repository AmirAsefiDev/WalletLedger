using BuildingBlocks;
using Ledger.Domain.Common;

namespace Ledger.Domain;

public class JournalEntry : AggregateRoot
{
    private JournalEntry()
    {
    }

    private readonly List<JournalLineItem> _lineItems = new();
    public IReadOnlyCollection<JournalLineItem> LineItems => _lineItems.AsReadOnly();
    public ReferenceType ReferenceType { get; private set; }
    public Guid ReferenceId { get; private set; }
    public Guid CorrelationId { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public DateTimeOffset PostedAt { get; private set; }

    private JournalEntry(ReferenceType referenceType, Guid referenceId,
        Guid correlationId, string description, DateTimeOffset postedAt)
    {
        Id = Guid.NewGuid();
        CorrelationId = correlationId;
        ReferenceId = referenceId;
        Description = description;
        PostedAt = postedAt;
        ReferenceType = referenceType;
    }

    public static JournalEntry Create(ReferenceType referenceType, Guid referenceId, Guid correlationId,
        string description, List<JournalLineDraft> lineItems)
    {
        if (referenceId == Guid.Empty)
            throw new DomainException("referenceId must have valid value");
        if (correlationId == Guid.Empty)
            throw new DomainException("correlationId must have valid value");
        if (lineItems == null || lineItems.Count < 2)
            throw new DomainException("Line item must have at least 2");
        if (string.IsNullOrWhiteSpace(description))
            throw new DomainException("description must have value.");
        if (!Enum.IsDefined(referenceType))
            throw new DomainException("Please send valid reference Type.");
        var entry = new JournalEntry(referenceType, referenceId, correlationId, description, DateTimeOffset.UtcNow);

        long totalDebit = 0;
        long totalCredit = 0;
        string? firstCurrency = null;

        foreach (var lineItem in lineItems)
        {
            if (lineItem == null)
                throw new DomainException("Journal line cannot be null");

            if (lineItem.LedgerAccountId == Guid.Empty)
                throw new DomainException("LedgerAccountId cannot be null");

            if (lineItem.AmountMinor <= 0)
                throw new DomainException("AmountMinor must be greater than 0.");

            var normalizedCurrency = Utils.NormalizeAndValidateCurrency(lineItem.Currency);
            firstCurrency ??= normalizedCurrency;
            if (normalizedCurrency != firstCurrency)
                throw new DomainException("All Journal line item must have same currency");

            checked
            {
                switch (lineItem.Direction)
                {
                    case EntryDirection.Debit:
                        totalDebit += lineItem.AmountMinor;
                        break;
                    case EntryDirection.Credit:
                        totalCredit += lineItem.AmountMinor;
                        break;
                    default:
                        throw new DomainException("Invalid entry direction.");
                }
            }

            entry._lineItems.Add(new JournalLineItem(entry.Id, lineItem.LedgerAccountId,
                lineItem.AmountMinor, normalizedCurrency, lineItem.Direction));
        }

        if (totalCredit == 0 || totalDebit == 0)
            throw new DomainException("Journal entry must have at least one credit and one debit line.");
        if (totalCredit != totalDebit)
            throw new DomainException(
                $"Journal entry is unbalanced: The total credit({totalCredit}) doesn't match with total debit({totalDebit})");
        return entry;
    }
}

public record JournalLineDraft(Guid LedgerAccountId, long AmountMinor, string Currency, EntryDirection Direction);

public enum ReferenceType
{
    TopUp = 1,

    //Withdrawal,
    Transfer
    //Revenue
}