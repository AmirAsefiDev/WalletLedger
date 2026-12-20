using MediatR;

namespace Wallet.Application.Features.CompleteTopUp;

public record CompleteTopUpCommand(Guid TopUpId, Guid WalletId, long AmountMinor, string Currency) : IRequest;