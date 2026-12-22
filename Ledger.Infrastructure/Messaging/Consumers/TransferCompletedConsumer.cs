using Contracts.Events;
using Ledger.Application.Features.PostTransferJournal;
using Ledger.Infrastructure.Persistence.Inbox;
using MassTransit;
using MediatR;

namespace Ledger.Infrastructure.Messaging.Consumers;

public class TransferCompletedConsumer : IConsumer<TransferCompleted>
{
    private readonly ISender _sender;
    private readonly IInboxProcessor _inboxProcessor;

    public TransferCompletedConsumer(ISender sender, IInboxProcessor inboxProcessor)
    {
        _sender = sender;
        _inboxProcessor = inboxProcessor;
    }

    public async Task Consume(ConsumeContext<TransferCompleted> context)
    {
        var msg = context.Message;
        var command = new PostTransferJournalCommand(msg.TransferId, msg.FromWalletId, msg.ToWalletId,
            msg.AmountMinor, msg.Currency, context.CorrelationId, msg.EventId);
        await _inboxProcessor.ExecuteAsync(context.MessageId.Value, nameof(TransferCompletedConsumer),
            ct => _sender.Send(command, ct), context.CancellationToken);
    }
}