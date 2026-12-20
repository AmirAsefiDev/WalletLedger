using MediatR;

namespace Wallet.Application.Features.FailTopUp;

public record FailTopUpCommand(
    Guid TopUpId,
    Guid WalletId,
    string Reason) : IRequest;