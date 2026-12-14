using MediatR;

namespace Wallet.Application.Features.CreateWallet;

public sealed record CreateWalletCommand(string Currency) : IRequest<CreateWalletResponse>
{
}