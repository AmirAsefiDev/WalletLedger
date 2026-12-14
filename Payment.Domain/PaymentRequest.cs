using BuildingBlocks;
using Payment.Domain.Common;

namespace Payment.Domain;

public class PaymentRequest : AggregateRoot
{
    public Guid TopUpId { get; private set; }
    public Guid WalletId { get; private set; }
    public long AmountMinor { get; private set; }
    public string Currency { get; private set; } = string.Empty;
    public PaymentStatus Status { get; private set; }
    public string? ProviderReference { get; private set; }
    public byte[] RowVersion { get; private set; } = [];
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private PaymentRequest()
    {
    }

    public PaymentRequest(Guid topUpId, Guid walletId, long amountMinor, string currency)
    {
        if (topUpId == Guid.Empty)
            throw new DomainException("topUpId must have valid value");
        if (walletId == Guid.Empty)
            throw new DomainException("walletId must have valid value");
        var normalizedCurrency = Utils.NormalizeAndValidateCurrency(currency);
        if (amountMinor <= 0)
            throw new DomainException("AmountMinor must be greater than 0.");

        Currency = normalizedCurrency;
        Id = Guid.NewGuid();
        Status = PaymentStatus.Pending;
        AmountMinor = amountMinor;
        WalletId = walletId;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = CreatedAt;
        TopUpId = topUpId;
    }

    public void AttachProviderReference(string providerReference)
    {
        if (string.IsNullOrWhiteSpace(providerReference))
            throw new DomainException("ProviderReference can not be empty or null.");
        if (Status != PaymentStatus.Pending)
            throw new DomainException(
                $"Provider reference can only be attached when status is Pending. Current status: {Status}.");
        ProviderReference = providerReference.Trim();
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void MarkSucceeded(string providerReference)
    {
        if (string.IsNullOrWhiteSpace(providerReference))
            throw new DomainException("ProviderReference can not be empty or null.");
        if (Status != PaymentStatus.Pending)
            throw new DomainException($"Only pending status is mark able to succeeded.Current status: {Status}.");
        ProviderReference = providerReference.Trim();
        Status = PaymentStatus.Succeeded;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void MarkFailed(string? providerReference)
    {
        if (Status != PaymentStatus.Pending)
            throw new DomainException($"Only pending payments can be marked as failed. Current status: {Status}.");
        if (!string.IsNullOrWhiteSpace(providerReference))
            ProviderReference = providerReference.Trim();
        Status = PaymentStatus.Failed;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}

public enum PaymentStatus
{
    Pending = 1,
    Failed,
    Succeeded
}