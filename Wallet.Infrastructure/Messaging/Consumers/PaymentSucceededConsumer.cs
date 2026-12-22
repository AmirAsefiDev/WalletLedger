using Contracts.Events;
using MassTransit;
using MediatR;
using Wallet.Application.Features.CompleteTopUp;
using Wallet.Application.Features.TopUp;
using Wallet.Infrastructure.Persistence.Inbox;

namespace Wallet.Infrastructure.Messaging.Consumers;

public sealed class PaymentSucceededConsumer : IConsumer<PaymentSucceeded>
{
    private readonly ISender _sender;
    private readonly IInboxProcessor _inboxProcessor;

    public PaymentSucceededConsumer(ISender sender, IInboxProcessor inboxProcessor)
    {
        _sender = sender;
        _inboxProcessor = inboxProcessor;
    }

    public async Task Consume(ConsumeContext<PaymentSucceeded> context)
    {
        var msg = context.Message;
        await _inboxProcessor.ExecuteAsync(context.MessageId.Value, nameof(PaymentSucceededConsumer), ct =>
                _sender.Send(new CompleteTopUpCommand(msg.TopUpId, msg.WalletId, msg.AmountMinor, msg.Currency), ct),
            context.CancellationToken);
    }
}