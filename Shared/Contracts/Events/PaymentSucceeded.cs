namespace Contracts.Events;

public sealed record PaymentSucceeded(
    Guid PaymentRequestId,
    Guid TopUpId,
    Guid WalletId,
    long AmountMinor,
    string Currency,
    string ProviderEventId,
    Guid EventId,
    DateTimeOffset OccurredAtUtc);