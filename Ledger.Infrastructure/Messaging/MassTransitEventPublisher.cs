using Ledger.Application.Common.Interfaces.Infrastructure;
using MassTransit;

namespace Ledger.Infrastructure.Messaging;

public class MassTransitEventPublisher : IIntegrationEventPublisher
{
    private readonly IPublishEndpoint _publishEndpoint;

    public MassTransitEventPublisher(IPublishEndpoint publishEndpoint)
    {
        _publishEndpoint = publishEndpoint;
    }

    public async Task PublishAsync<T>(T message, CancellationToken ct) where T : class
    {
        await _publishEndpoint.Publish(message, ct);
    }
}