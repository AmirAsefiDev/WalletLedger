using Contracts.Events;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace Ledger.Infrastructure.Messaging.Consumers;

public class TransferCompletedFaultConsumer : IConsumer<Fault<TransferCompleted>>
{
    private readonly ILogger<TransferCompletedFaultConsumer> _logger;

    public TransferCompletedFaultConsumer(ILogger<TransferCompletedFaultConsumer> logger)
    {
        _logger = logger;
    }

    public Task Consume(ConsumeContext<Fault<TransferCompleted>> context)
    {
        var fault = context.Message;
        var error = fault.Exceptions.FirstOrDefault()?.Message ?? "Unknown error";
        _logger.LogCritical(
            "CRITICAL FAULT for TransferCompleted {{TransferId}} ({{AmountMinor}} {{Currency}}): {{Error}}",
            fault.Message.TransferId, fault.Message.AmountMinor, fault.Message.Currency, error);
        return Task.CompletedTask;
    }
}