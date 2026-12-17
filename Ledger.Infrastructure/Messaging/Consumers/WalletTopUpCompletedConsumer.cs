using Contracts.Events;
using Ledger.Application.Features.PostTopUpJournal;
using MassTransit;
using MediatR;

namespace Ledger.Infrastructure.Messaging.Consumers;

public class WalletTopUpCompletedConsumer : IConsumer<WalletTopUpCompleted>
{
    private readonly ISender _sender;

    public WalletTopUpCompletedConsumer(ISender sender)
    {
        _sender = sender;
    }

    public async Task Consume(ConsumeContext<WalletTopUpCompleted> context)
    {
        var msg = context.Message;
        await _sender.Send(new PostTopUpJournalCommand(msg.WalletId, msg.TopUpId, msg.AmountMinor, msg.Currency,
            context.CorrelationId, msg.EventId));
    }
}