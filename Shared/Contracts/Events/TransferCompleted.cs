namespace Contracts.Events;

public sealed record TransferCompleted(
    Guid TransferId,
    Guid FromWalletId,
    Guid ToWalletId,
    long AmountMinor,
    string Currency,
    Guid EventId,
    DateTimeOffset OccurredAtUtc);