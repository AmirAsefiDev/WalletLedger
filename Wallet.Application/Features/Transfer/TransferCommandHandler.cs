using Contracts.Events;
using MediatR;
using Wallet.Application.Common.Interfaces.Auth;
using Wallet.Application.Common.Interfaces.Infrastructure;
using Wallet.Application.Common.Interfaces.Persistence;

namespace Wallet.Application.Features.Transfer;

public sealed class TransferCommandHandler : IRequestHandler<TransferCommand, TransferResponse>
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IWalletRepository _walletRepository;
    private readonly IIntegrationEventPublisher _eventPublisher;

    public TransferCommandHandler(ICurrentUserService currentUserService, IWalletRepository walletRepository,
        IIntegrationEventPublisher eventPublisher)
    {
        _currentUserService = currentUserService;
        _walletRepository = walletRepository;
        _eventPublisher = eventPublisher;
    }

    public async Task<TransferResponse> Handle(TransferCommand request, CancellationToken cancellationToken)
    {
        var wallets = await _walletRepository.GetByIdsOrderedForUpdateAsync(request.FromWalletId, request.ToWalletId,
            cancellationToken);
        if (wallets == null) throw new KeyNotFoundException("Wallets are not found.");


        var transferId = Guid.NewGuid();
        var fromWallet = wallets.FirstOrDefault(x => x.Id == request.FromWalletId)
                         ?? throw new KeyNotFoundException("Source wallet was not found.");
        if (fromWallet.UserId != _currentUserService.UserId) throw new UnauthorizedAccessException();

        fromWallet.Debit(request.AmountMinor, fromWallet.Currency);
        var transferOut = Domain.WalletTransaction.CreateTransferOut(request.AmountMinor, fromWallet.Currency,
            request.ToWalletId,
            request.FromWalletId, transferId);
        _walletRepository.AddTransaction(transferOut);


        var toWallet = wallets.FirstOrDefault(x => x.Id == request.ToWalletId) ??
                       throw new KeyNotFoundException("Destination wallet was not found.");
        toWallet.Credit(request.AmountMinor, fromWallet.Currency);
        var transferIn = Domain.WalletTransaction.CreateTransferIn(request.AmountMinor, fromWallet.Currency,
            request.FromWalletId,
            request.ToWalletId, transferId);
        _walletRepository.AddTransaction(transferIn);

        await _walletRepository.SaveChangesAsync(cancellationToken);

        //publish event
        await _eventPublisher.PublishAsync(
            new TransferCompleted(transferId, fromWallet.Id, toWallet.Id, request.AmountMinor, fromWallet.Currency,
                Guid.NewGuid(), DateTimeOffset.UtcNow), cancellationToken);

        return new TransferResponse(transferId, request.FromWalletId, request.ToWalletId, request.AmountMinor,
            fromWallet.Currency, fromWallet.AvailableMinor);
    }
}