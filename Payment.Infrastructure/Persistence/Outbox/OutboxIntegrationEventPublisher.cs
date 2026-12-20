using System.Text.Json;
using Payment.Application.Common.Interfaces.Infrastructure;

namespace Payment.Infrastructure.Persistence.Outbox;

public class OutboxIntegrationEventPublisher : IIntegrationEventPublisher
{
    private readonly PaymentDbContext _db;

    public OutboxIntegrationEventPublisher(PaymentDbContext db)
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