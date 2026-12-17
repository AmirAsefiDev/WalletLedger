using MediatR;

namespace Ledger.Application.Features.PostTransferJournal;

public record PostTransferJournalCommand(
    Guid TransferId,
    Guid FromWalletId,
    Guid ToWalletId,
    long AmountMinor,
    string Currency,
    Guid? CorrelationId,
    Guid EventId) : IRequest;