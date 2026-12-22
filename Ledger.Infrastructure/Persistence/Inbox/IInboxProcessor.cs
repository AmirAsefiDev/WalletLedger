namespace Ledger.Infrastructure.Persistence.Inbox;

public interface IInboxProcessor
{
    Task ExecuteAsync(Guid messageId, string consumerName, Func<CancellationToken, Task> action, CancellationToken ct);
}