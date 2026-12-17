using Contracts.Events;
using MediatR;
using Wallet.Application.Common.Interfaces.Infrastructure;
using Wallet.Application.Common.Interfaces.Persistence;
using Wallet.Domain;

namespace Wallet.Application.Features.CompleteTopUp;

public record CompleteTopUpCommand(Guid TopUpId, Guid WalletId, long AmountMinor, string Currency) : IRequest;

public sealed class CompleteTopUpHandler : IRequestHandler<CompleteTopUpCommand>
{
    private readonly IWalletRepository _walletRepository;
    private readonly IIntegrationEventPublisher _eventPublisher;

    public CompleteTopUpHandler(IWalletRepository walletRepository, IIntegrationEventPublisher eventPublisher)
    {
        _walletRepository = walletRepository;
        _eventPublisher = eventPublisher;
    }

    public async Task Handle(CompleteTopUpCommand request, CancellationToken cancellationToken)
    {
        var wallet = await _walletRepository.GetByIdAsync(request.WalletId, cancellationToken);
        if (wallet is null)
            throw new InvalidOperationException($"Wallet with id {request.WalletId} not found.");
        var walletTransaction =
            await _walletRepository.LookupTransactionBy(WalletTransactionType.TopUp, request.WalletId, request.TopUpId,
                cancellationToken);
        if (walletTransaction is null)
            throw new InvalidOperationException(
                $"WalletTransaction with id {request.WalletId}, topUpId {request.TopUpId} not found.");
        if (walletTransaction.Status == WalletTransactionStatus.Succeeded)
            return;
        if (walletTransaction.Status == WalletTransactionStatus.Failed)
            throw new InvalidOperationException(
                "this operation already finished with failed status,not allowed to execute twice");
        if (wallet.Currency != request.Currency || walletTransaction.AmountMinor != request.AmountMinor)
            throw new ArgumentException("Invalid data in payment succeeded event");
        wallet.Credit(request.AmountMinor, request.Currency);

        walletTransaction.MarkSucceeded();
        await _walletRepository.SaveChangesAsync(cancellationToken);

        await _eventPublisher.PublishAsync(
            new WalletTopUpCompleted(wallet.Id, request.TopUpId, request.AmountMinor, request.Currency, Guid.NewGuid(),
                DateTimeOffset.UtcNow), cancellationToken);
    }
}