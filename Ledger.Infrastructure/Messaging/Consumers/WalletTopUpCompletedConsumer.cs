using Contracts.Events;
using Ledger.Application.Features.PostTopUpJournal;
using Ledger.Infrastructure.Persistence.Inbox;
using MassTransit;
using MediatR;

namespace Ledger.Infrastructure.Messaging.Consumers;

public class WalletTopUpCompletedConsumer : IConsumer<WalletTopUpCompleted>
{
    private readonly ISender _sender;
    private readonly IInboxProcessor _inboxProcessor;

    public WalletTopUpCompletedConsumer(ISender sender, IInboxProcessor inboxProcessor)
    {
        _sender = sender;
        _inboxProcessor = inboxProcessor;
    }

    public async Task Consume(ConsumeContext<WalletTopUpCompleted> context)
    {
        var msg = context.Message;
        var command = new PostTopUpJournalCommand(msg.WalletId, msg.TopUpId, msg.AmountMinor, msg.Currency,
            context.CorrelationId, msg.EventId);
        await _inboxProcessor.ExecuteAsync(context.MessageId.Value, nameof(WalletTopUpCompletedConsumer),
            ct => _sender.Send(command, ct), context.CancellationToken);
    }
}