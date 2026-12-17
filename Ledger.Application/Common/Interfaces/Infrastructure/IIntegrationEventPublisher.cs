namespace Ledger.Application.Common.Interfaces.Infrastructure;

public interface IIntegrationEventPublisher
{
    Task PublishAsync<T>(T message, CancellationToken ct) where T : class;
}