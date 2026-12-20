using System.Text.Json;
using Wallet.Application.Common.Interfaces.Infrastructure;
using Wallet.Infrastructure.Persistence.Context;

namespace Wallet.Infrastructure.Persistence.Outbox;

public class OutboxIntegrationEventPublisher : IIntegrationEventPublisher
{
    private readonly WalletDbContext _db;

    public OutboxIntegrationEventPublisher(WalletDbContext db)
    {
        _db = db;
    }

    public Task PublishAsync<T>(T message, CancellationToken cancellationToken) where T : class
    {
        var type = message.GetType();
        var eventType = type.AssemblyQualifiedName ?? type.FullName;
        var payload = JsonSerializer.Serialize(message, type);
        _db.OutboxMessages.Add(new OutboxMessage(Guid.NewGuid(), eventType, payload, DateTimeOffset.UtcNow));
        return Task.CompletedTask;
    }
}