namespace Contracts.Events;

public sealed record WalletTopUpCompleted(
    Guid WalletId,
    Guid TopUpId,
    long AmountMinor,
    string Currency,
    Guid EventId,
    DateTimeOffset OccurredAtUtc);