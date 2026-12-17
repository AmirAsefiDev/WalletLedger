namespace Wallet.Application.Common.Interfaces.Infrastructure;

public interface IIntegrationEventPublisher
{
    Task PublishAsync<T>(T message, CancellationToken cancellationToken) where T : class;
}