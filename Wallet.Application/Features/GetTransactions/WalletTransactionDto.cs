using Wallet.Domain;

namespace Wallet.Application.Features.GetTransactions;

public sealed record WalletTransactionDto
{
    public Guid Id { get; init; }
    public Guid WalletId { get; init; }
    public WalletTransactionType Type { get; init; }
    public WalletTransactionStatus Status { get; init; }
    public long AmountMinor { get; init; }
    public string Currency { get; init; } = string.Empty;
    public Guid? CounterpartyWalletId { get; init; }
    public Guid ReferenceId { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}