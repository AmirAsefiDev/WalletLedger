using MediatR;
using Wallet.Application.Common.Interfaces.Auth;
using Wallet.Application.Common.Interfaces.Infrastructure;
using Wallet.Application.Common.Interfaces.Persistence;
using Wallet.Domain;

namespace Wallet.Application.Features.TopUp;

public class TopUpHandler : IRequestHandler<TopUpCommand, TopUpResponse>
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IWalletRepository _walletRepository;
    private readonly IPaymentClients _paymentClients;

    public TopUpHandler(ICurrentUserService currentUserService, IWalletRepository walletRepository,
        IPaymentClients paymentClients)
    {
        _currentUserService = currentUserService;
        _walletRepository = walletRepository;
        _paymentClients = paymentClients;
    }

    public async Task<TopUpResponse> Handle(TopUpCommand request, CancellationToken cancellationToken)
    {
        var wallet = await _walletRepository.GetByIdAsNoTrackingAsync(request.WalletId, cancellationToken);
        if (wallet is null) throw new KeyNotFoundException($"Wallet with id {request.WalletId} not found");

        if (wallet.UserId != _currentUserService.UserId) throw new UnauthorizedAccessException();

        var topUpId = Guid.NewGuid();
        var chargePayment = await _paymentClients.ChargeAsync(topUpId, wallet.UserId, wallet.Id, request.AmountMinor,
            wallet.Currency,
            cancellationToken);
        _walletRepository.AddTransaction(
            WalletTransaction.CreatePendingTopUp(request.AmountMinor, wallet.Currency, wallet.Id, topUpId));
        await _walletRepository.SaveChangesAsync(cancellationToken);

        return new TopUpResponse(wallet.Id, topUpId, chargePayment.PaymentRequestId, chargePayment.ProviderReference,
            chargePayment.Status);
    }
}