using BuildingBlocks;
using Ledger.Domain.Common;

namespace Ledger.Domain;

public class LedgerAccount : AggregateRoot
{
    public string Code { get; private set; } = string.Empty;
    public AccountType Type { get; private set; }
    public Guid? ExternalAccountId { get; private set; }
    public string Currency { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }

    private LedgerAccount()
    {
    }

    private LedgerAccount(Guid id, string code, DateTimeOffset createdAt, Guid? externalAccountId, string currency,
        AccountType type) : this()
    {
        Id = id;
        Code = code;
        CreatedAt = createdAt;
        ExternalAccountId = externalAccountId;
        Currency = currency;
        Type = type;
    }


    public static LedgerAccount CreateSystemAccount(string code, AccountType type, string currency)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("code cannot be empty.");
        var normalizedCurrency = Utils.NormalizeAndValidateCurrency(currency);
        if (!Enum.IsDefined(type))
            throw new DomainException("please send the valid AccountType.");

        return new LedgerAccount(Guid.NewGuid(), code.Trim().ToUpperInvariant(),
            DateTimeOffset.UtcNow, null, normalizedCurrency, type);
    }

    public static LedgerAccount CreateWalletAccount(Guid walletId, string currency)
    {
        if (walletId == Guid.Empty)
            throw new DomainException("walletId cannot be empty.");
        var normalizedCurrency = Utils.NormalizeAndValidateCurrency(currency);
        return new LedgerAccount(Guid.NewGuid(), $"WALLET_{walletId:N}_{normalizedCurrency}",
            DateTimeOffset.UtcNow, walletId, normalizedCurrency,
            AccountType.Liability);
    }
}

public enum AccountType
{
    Asset = 1,

    Liability
    //Revenue
}

public enum EntryDirection
{
    Debit = 1,
    Credit
}