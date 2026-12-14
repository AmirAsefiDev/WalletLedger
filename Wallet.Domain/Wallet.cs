using BuildingBlocks;
using Wallet.Domain.Common;

namespace Wallet.Domain;

public class Wallet : AggregateRoot
{
    private Wallet()
    {
    }

    public Wallet(Guid userId, string currency)
    {
        if (userId == Guid.Empty)
            throw new DomainException("userId must have valid value");
        if (string.IsNullOrWhiteSpace(currency))
            throw new DomainException("currency cannot be empty.");

        Id = Guid.NewGuid();
        ;
        UserId = userId;
        Currency = Utils.NormalizeAndValidateCurrency(currency);
        BalanceMinor = 0;
        HeldMinor = 0;
        CreatedAt = DateTimeOffset.UtcNow;
        RowVersion = [];
    }

    public Guid UserId { get; private set; }
    public long BalanceMinor { get; private set; }
    public long HeldMinor { get; private set; } = 0;
    public long AvailableMinor => BalanceMinor - HeldMinor;
    public string Currency { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public byte[] RowVersion { get; private set; } = [];

    public void Credit(long amountMinor, string currency)
    {
        ValidationTransaction(amountMinor, currency);
        checked
        {
            BalanceMinor += amountMinor;
        }

        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Debit(long amountMinor, string currency)
    {
        ValidationTransaction(amountMinor, currency);
        if (AvailableMinor < amountMinor)
            throw new DomainException("Insufficient balance");

        checked
        {
            BalanceMinor -= amountMinor;
        }

        UpdatedAt = DateTimeOffset.UtcNow;
    }

    private void ValidationTransaction(long amountMinor, string currency)
    {
        if (amountMinor <= 0)
            throw new DomainException("Amount minor must more than 0");
        if (string.IsNullOrWhiteSpace(currency))
            throw new DomainException("currency cannot be empty.");
        var normalize = currency.Trim().ToUpperInvariant();
        if (Currency != normalize)
            throw new DomainException("currency must match");
    }
}