using FluentValidation;
using MediatR;
using Wallet.Application.Features.TopUp;

namespace Wallet.Application.Features.TopUp;

public sealed record TopUpCommand(Guid WalletId, long AmountMinor) : IRequest<TopUpResponse>;

public class TopUpValidator : AbstractValidator<TopUpCommand>
{
    public TopUpValidator()
    {
        RuleFor(x => x.WalletId).NotEmpty().WithMessage("Please enter valid value for WalletId");
        RuleFor(x => x.AmountMinor).GreaterThan(0).WithMessage("Amount must be greater than 0 in cent 1$ => 100 cent");
    }
}