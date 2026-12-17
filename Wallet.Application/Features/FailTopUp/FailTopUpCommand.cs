using MediatR;
using Wallet.Application.Common.Interfaces.Persistence;
using Wallet.Domain;

namespace Wallet.Application.Features.FailTopUp;

public record FailTopUpCommand(
    Guid TopUpId,
    Guid WalletId,
    string Reason) : IRequest;

public sealed class FailTopUpHandler : IRequestHandler<FailTopUpCommand>
{
    private readonly IWalletRepository _walletRepository;

    public FailTopUpHandler(IWalletRepository walletRepository)
    {
        _walletRepository = walletRepository;
    }

    public async Task Handle(FailTopUpCommand request, CancellationToken cancellationToken)
    {
        var walletTransaction =
            await _walletRepository.LookupTransactionBy(WalletTransactionType.TopUp, request.WalletId, request.TopUpId);
        if (walletTransaction is null)
            throw new InvalidOperationException(
                $"WalletTransaction with id {request.WalletId}, topUpId {request.TopUpId} not found.");
        if (walletTransaction.Status != WalletTransactionStatus.Pending)
            return;
        walletTransaction.MarkFailed();
        await _walletRepository.SaveChangesAsync(cancellationToken);
    }
}