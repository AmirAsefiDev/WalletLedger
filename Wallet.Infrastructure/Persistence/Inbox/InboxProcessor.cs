using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Wallet.Application.Common.Interfaces.Infrastructure;
using Wallet.Infrastructure.Persistence.Context;

namespace Wallet.Infrastructure.Persistence.Inbox;

public class InboxProcessor : IInboxProcessor
{
    private readonly WalletDbContext _db;
    private readonly ILogger<InboxProcessor> _logger;

    public InboxProcessor(WalletDbContext db, ILogger<InboxProcessor> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task ExecuteAsync(Guid messageId, string consumerName, Func<CancellationToken, Task> action,
        CancellationToken ct)
    {
        if (messageId == Guid.Empty)
            throw new ArgumentException("MessageId cannot be empty.", nameof(messageId));

        ArgumentException.ThrowIfNullOrWhiteSpace(consumerName);

        var nomalizedConsumerName = consumerName.Trim();
        if (await _db.InboxMessages.AnyAsync(x => x.MessageId == messageId && x.ConsumerName == nomalizedConsumerName,
                ct))
        {
            _logger.LogInformation(
                "Duplicate message skipped (pre-check). MessageId: {MessageId}, Consumer: {ConsumerName}",
                messageId,
                nomalizedConsumerName);
            return;
        }

        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        try
        {
            try
            {
                var inboxMessage = new InboxMessage(Guid.NewGuid(), messageId, nomalizedConsumerName,
                    DateTimeOffset.UtcNow);
                _db.InboxMessages.Add(inboxMessage);
                await _db.SaveChangesAsync(ct);
            }
            catch (DbUpdateException e) when (e.InnerException is SqlException { Number: 2627 or 2601 })
            {
                await tx.RollbackAsync(CancellationToken.None);
                _logger.LogWarning(
                    "Duplicate message skipped with messageID: {messageId} and  consumer name:{consumerName}",
                    messageId, nomalizedConsumerName);
                return;
            }

            await action(ct);
            await tx.CommitAsync(ct);
        }
        catch
        {
            await tx.RollbackAsync(CancellationToken.None);
            throw;
        }
    }
}