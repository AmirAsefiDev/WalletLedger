namespace Payment.Infrastructure.Persistence.Outbox;

public sealed class OutboxMessage
{
    private OutboxMessage()
    {
    }

    public OutboxMessage(Guid id, string eventType, string payload, DateTimeOffset occurredAtUtc)
    {
        Id = id;
        EventType = eventType;
        Payload = payload;
        OccurredAtUtc = occurredAtUtc;
        RetryCount = 0;
        ProcessedAtUtc = null;
        Error = null;
    }

    public Guid Id { get; private set; }
    public string EventType { get; private set; } = string.Empty;
    public string Payload { get; private set; } = string.Empty;
    public DateTimeOffset OccurredAtUtc { get; private set; }
    public DateTimeOffset? ProcessedAtUtc { get; private set; }
    public int RetryCount { get; private set; }
    public string? Error { get; private set; }

    public void MarkAsProcessed()
    {
        ProcessedAtUtc = DateTimeOffset.UtcNow;
    }

    public void RecordFailure(string? errorMessage)
    {
        RetryCount++;
        Error = errorMessage?.Length > 2000 ? errorMessage[..2000] : errorMessage;
    }
}