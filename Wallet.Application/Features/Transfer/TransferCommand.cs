using FluentValidation;
using MediatR;
using Wallet.Application.Features.CreateWallet;

namespace Wallet.Application.Features.Transfer;

public sealed class TransferValidator : AbstractValidator<TransferCommand>
{
    public TransferValidator()
    {
        RuleFor(x => x.ToWalletId).NotEmpty().WithMessage("Please enter valid value for ToWalletId");
        RuleFor(x => x.FromWalletId).NotEmpty().WithMessage("Please enter valid value for FromWalletId");
        RuleFor(x => x.AmountMinor).GreaterThan(0).WithMessage("Amount must be greater than 0 in cent 1$ => 100 cent");

        RuleFor(x => x).Must(x => x.FromWalletId != x.ToWalletId)
            .WithMessage("Source and destination wallets must be different.");
    }
}

public sealed record TransferCommand(Guid FromWalletId, Guid ToWalletId, long AmountMinor) : IRequest<TransferResponse>
{
}

public sealed record TransferResponse(
    Guid TransferId,
    Guid FromWalletId,
    Guid ToWalletId,
    long AmountMinor,
    string Currency,
    long AvailableMinor);