using Ledger.Application.Common.Interfaces.Infrastructure;
using MediatR;

namespace Ledger.Application.Features.PostTopUpJournal;

public record PostTopUpJournalCommand(
    Guid WalletId,
    Guid TopUpId,
    long AmountMinor,
    string Currency,
    Guid? CorrelationId,
    Guid EventId) : IRequest;