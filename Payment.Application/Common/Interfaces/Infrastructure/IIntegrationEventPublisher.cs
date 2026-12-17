namespace Payment.Application.Common.Interfaces.Infrastructure;

public interface IIntegrationEventPublisher
{
    Task PublishAsync<T>(T message, CancellationToken cancellationToken = default) where T : class;
}