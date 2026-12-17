using Contracts.Events;
using MassTransit;
using MediatR;
using Wallet.Application.Features.CompleteTopUp;
using Wallet.Application.Features.TopUp;

namespace Wallet.Infrastructure.Messaging.Consumers;

public sealed class PaymentSucceededConsumer : IConsumer<PaymentSucceeded>
{
    private readonly ISender _sender;

    public PaymentSucceededConsumer(ISender sender)
    {
        _sender = sender;
    }

    public Task Consume(ConsumeContext<PaymentSucceeded> context)
    {
        var msg = context.Message;
        return _sender.Send(new CompleteTopUpCommand(msg.TopUpId, msg.WalletId, msg.AmountMinor, msg.Currency),
            context.CancellationToken);
    }
}