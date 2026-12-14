using MediatR;

namespace Ledger.Application.Features.GetWalletEntries;

public record GetWalletEntriesQuery(
    Guid WalletId,
    int Page = 1,
    int PageSize = 50) : IRequest<IReadOnlyList<WalletLedgerEntryDto>>;