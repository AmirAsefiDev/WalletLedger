namespace Contracts.Events;

public sealed record PaymentFailed(
    Guid PaymentRequestId,
    Guid TopUpId,
    Guid WalletId,
    string Reason,
    Guid EventId,
    DateTimeOffset OccurredAtUtc);