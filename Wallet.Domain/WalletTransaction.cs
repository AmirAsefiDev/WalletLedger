using BuildingBlocks;
using System.Transactions;

namespace Wallet.Domain;

public class WalletTransaction : AggregateRoot
{
    private WalletTransaction()
    {
    }

    private WalletTransaction(long amountMinor, string currency, WalletTransactionType type,
        Guid? counterpartyWalletId, WalletTransactionStatus status, Guid walletId, Guid referenceId)
    {
        if (amountMinor <= 0)
            throw new DomainException("Amount minor must more than 0");
        if (walletId == Guid.Empty)
            throw new DomainException("walletId must have valid value");
        if (referenceId == Guid.Empty)
            throw new DomainException("referenceId must have valid value");
        NormalizeAndValidateCurrency(currency);
        if (!Enum.IsDefined(type))
            throw new DomainException("Please send the valid Wallet transaction type.");
        if (!Enum.IsDefined(status))
            throw new DomainException("Please send the valid Wallet transaction status.");

        Status = status;
        Type = type;
        WalletId = walletId;
        Id = Guid.NewGuid();
        ReferenceId = referenceId;
        CounterpartyWalletId = counterpartyWalletId;
        AmountMinor = amountMinor;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public Guid WalletId { get; private set; }
    public WalletTransactionType Type { get; private set; }
    public WalletTransactionStatus Status { get; private set; }
    public long AmountMinor { get; private set; }
    public string Currency { get; private set; } = string.Empty;
    public Guid? CounterpartyWalletId { get; private set; }
    public Guid ReferenceId { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public static WalletTransaction CreatePendingTopUp(long amountMinor, string currency, Guid walletId,
        Guid referenceId)
    {
        return new WalletTransaction(amountMinor, currency, WalletTransactionType.TopUp,
            null, WalletTransactionStatus.Pending, walletId, referenceId);
    }

    public static WalletTransaction CreateTransferOut(long amountMinor, string currency,
        Guid counterpartyWalletId, Guid walletId, Guid referenceId)
    {
        return CreateTransfer(amountMinor, currency, WalletTransactionType.TransferOut, counterpartyWalletId, walletId,
            referenceId);
    }

    public static WalletTransaction CreateTransferIn(long amountMinor, string currency,
        Guid counterpartyWalletId, Guid walletId, Guid referenceId)
    {
        return CreateTransfer(amountMinor, currency, WalletTransactionType.TransferIn, counterpartyWalletId, walletId,
            referenceId);
    }

    private static WalletTransaction CreateTransfer(long amountMinor, string currency, WalletTransactionType type,
        Guid counterpartyWalletId, Guid walletId, Guid referenceId)
    {
        if (counterpartyWalletId == Guid.Empty)
            throw new DomainException("counterpartyWalletId can not be empty");
        if (counterpartyWalletId == walletId)
            throw new DomainException("counterpartyWalletId can not be same with walletId they must be different");

        return new WalletTransaction(amountMinor, currency, type,
            counterpartyWalletId, WalletTransactionStatus.Succeeded, walletId, referenceId);
    }

    public void MarkSucceeded()
    {
        if (Status != WalletTransactionStatus.Pending)
            throw new DomainException($"Only pending status is mark able to succeededCurrent status: {Status}.");
        Status = WalletTransactionStatus.Succeeded;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void MarkFailed()
    {
        if (Status != WalletTransactionStatus.Pending)
            throw new DomainException($"Only pending status is mark able to failed.Current status: {Status}.");
        Status = WalletTransactionStatus.Failed;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    private void NormalizeAndValidateCurrency(string currency)
    {
        if (string.IsNullOrWhiteSpace(currency))
            throw new DomainException("currency cannot be empty.");
        var normalize = currency.Trim().ToUpperInvariant();
        if (normalize.Length != 3 || !normalize.All(char.IsAsciiLetterUpper))
            throw new DomainException("currency must be only 3-letter uppercase code");
        Currency = normalize;
    }
}

public enum WalletTransactionStatus
{
    Pending = 1,
    Succeeded,
    Failed
}

public enum WalletTransactionType
{
    TopUp = 1,
    TransferOut,
    TransferIn
}