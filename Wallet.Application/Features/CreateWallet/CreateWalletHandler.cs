using BuildingBlocks;
using MediatR;
using Wallet.Application.Common.Interfaces.Auth;
using Wallet.Application.Common.Interfaces.Persistence;

namespace Wallet.Application.Features.CreateWallet;

public sealed class CreateWalletHandler : IRequestHandler<CreateWalletCommand, CreateWalletResponse>
{
    private readonly IWalletRepository _walletRepository;
    private readonly ICurrentUserService _currentUserService;

    public CreateWalletHandler(
        IWalletRepository walletRepository,
        ICurrentUserService currentUserService)
    {
        _walletRepository = walletRepository;
        _currentUserService = currentUserService;
    }

    public async Task<CreateWalletResponse> Handle(
        CreateWalletCommand request,
        CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        var currency = request.Currency.Trim().ToUpperInvariant();

        if (await _walletRepository.ExistsForUserAndCurrencyAsync(userId, currency, cancellationToken))
            throw new DomainException($"User already has a {currency} wallet.");

        var wallet = new Domain.Wallet(userId, currency);
        _walletRepository.Add(wallet);
        await _walletRepository.SaveChangesForCreateAsync(cancellationToken);

        return new CreateWalletResponse(
            wallet.Id,
            wallet.UserId,
            wallet.Currency,
            wallet.BalanceMinor,
            wallet.HeldMinor,
            wallet.AvailableMinor,
            wallet.CreatedAt);
    }
}