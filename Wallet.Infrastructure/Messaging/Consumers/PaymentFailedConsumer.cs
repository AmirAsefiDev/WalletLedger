using Contracts.Events;
using MassTransit;
using MediatR;
using Wallet.Application.Features.FailTopUp;

namespace Wallet.Infrastructure.Messaging.Consumers;

public class PaymentFailedConsumer : IConsumer<PaymentFailed>
{
    private readonly ISender _sender;

    public PaymentFailedConsumer(ISender sender)
    {
        _sender = sender;
    }

    public Task Consume(ConsumeContext<PaymentFailed> context)
    {
        var msg = context.Message;
        return _sender.Send(new FailTopUpCommand(msg.TopUpId, msg.WalletId, msg.Reason));
    }
}