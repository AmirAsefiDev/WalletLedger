namespace Payment.Infrastructure.Persistence.Idempotency;

public sealed class IdempotencyRecord
{
    public Guid Id { get; init; }
    public Guid UserId { get; init; }
    public string Operation { get; init; } = string.Empty;
    public string Key { get; init; } = string.Empty;
    public string RequestHash { get; init; } = string.Empty;
    public int StatusCode { get; init; }
    public string ResponseBody { get; init; } = string.Empty;
    public DateTimeOffset CreatedAtUtc { get; init; }
    public DateTimeOffset ExpiresAtUtc { get; init; }
}