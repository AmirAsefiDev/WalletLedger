namespace Wallet.Infrastructure.Persistence.Inbox;

public class InboxMessage
{
    private InboxMessage()
    {
    }

    public InboxMessage(Guid id, Guid messageId, string consumerName, DateTimeOffset processedAtUtc)
    {
        Id = id;
        ProcessedAtUtc = processedAtUtc;
        ConsumerName = consumerName;
        MessageId = messageId;
    }

    public Guid Id { get; private set; }
    public Guid MessageId { get; private set; }
    public string ConsumerName { get; private set; } = string.Empty;
    public DateTimeOffset? ProcessedAtUtc { get; private set; }
}