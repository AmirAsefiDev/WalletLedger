using Contracts.Events;
using Ledger.Application.Features.PostTransferJournal;
using MassTransit;
using MediatR;

namespace Ledger.Infrastructure.Messaging.Consumers;

public class TransferCompletedConsumer : IConsumer<TransferCompleted>
{
    private readonly ISender _sender;

    public TransferCompletedConsumer(ISender sender)
    {
        _sender = sender;
    }

    public async Task Consume(ConsumeContext<TransferCompleted> context)
    {
        var msg = context.Message;
        await _sender.Send(new PostTransferJournalCommand(msg.TransferId, msg.FromWalletId, msg.ToWalletId,
            msg.AmountMinor, msg.Currency, context.CorrelationId, msg.EventId));
    }
}