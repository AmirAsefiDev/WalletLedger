using MediatR;

namespace Wallet.Application.Features.GetTransactions;

public sealed record GetTransactionsQuery(
    Guid WalletId,
    int Page = 1,
    int PageSize = 50) : IRequest<IReadOnlyList<WalletTransactionDto>>;