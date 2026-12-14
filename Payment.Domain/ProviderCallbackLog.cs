using BuildingBlocks;

namespace Payment.Domain;

public class ProviderCallbackLog : AggregateRoot
{
    public string ProviderEventId { get; private set; } = string.Empty;
    public Guid PaymentRequestId { get; private set; }
    public string? RawPayload { get; private set; }
    public PaymentStatus ReportedStatus { get; private set; }
    public DateTimeOffset ReceivedAt { get; private set; }
    public long AmountMinor { get; private set; }

    private ProviderCallbackLog()
    {
    }

    public ProviderCallbackLog(string providerEventId, Guid paymentRequestId,
        PaymentStatus reportedStatus, long amountMinor, string rawPayload)
    {
        if (string.IsNullOrWhiteSpace(providerEventId))
            throw new DomainException("providerEventId must have valid value");
        if (paymentRequestId == Guid.Empty)
            throw new DomainException("paymentRequestId must have valid value");
        if (!Enum.IsDefined(reportedStatus))
            throw new DomainException("Please send valid reported status.");
        if (amountMinor <= 0)
            throw new DomainException("AmountMinor must be greater than 0.");

        Id = Guid.NewGuid();
        ProviderEventId = providerEventId.Trim();
        PaymentRequestId = paymentRequestId;
        ReportedStatus = reportedStatus;
        AmountMinor = amountMinor;
        RawPayload = rawPayload;
        ReceivedAt = DateTimeOffset.UtcNow;
    }
}