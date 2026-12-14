using FluentValidation;

namespace Payment.Application.Features.ChargePayment;

public sealed class ChargePaymentValidator : AbstractValidator<ChargePaymentCommand>
{
    public ChargePaymentValidator()
    {
        RuleFor(x => x.TopUpId)
            .NotEmpty();

        RuleFor(x => x.WalletId)
            .NotEmpty();

        RuleFor(x => x.AmountMinor)
            .GreaterThan(0);

        RuleFor(x => x.Currency)
            .NotEmpty()
            .Length(3)
            .Matches("^[A-Za-z]{3}$")
            .WithMessage("Currency must be a 3-letter ISO code.");
    }
}