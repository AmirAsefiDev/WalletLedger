using Contracts.Events;
using MassTransit;
using MediatR;
using Wallet.Application.Features.FailTopUp;
using Wallet.Infrastructure.Persistence.Inbox;

namespace Wallet.Infrastructure.Messaging.Consumers;

public class PaymentFailedConsumer : IConsumer<PaymentFailed>
{
    private readonly ISender _sender;
    private readonly IInboxProcessor _inboxProcessor;

    public PaymentFailedConsumer(ISender sender, IInboxProcessor inboxProcessor)
    {
        _sender = sender;
        _inboxProcessor = inboxProcessor;
    }

    public async Task Consume(ConsumeContext<PaymentFailed> context)
    {
        var msg = context.Message;
        await _inboxProcessor.ExecuteAsync(context.MessageId.Value, nameof(PaymentFailedConsumer),
            ct => _sender.Send(new FailTopUpCommand(msg.TopUpId, msg.WalletId, msg.Reason), ct),
            context.CancellationToken);
    }
}