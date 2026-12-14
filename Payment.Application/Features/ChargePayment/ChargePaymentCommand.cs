using MediatR;

namespace Payment.Application.Features.ChargePayment;

public sealed record ChargePaymentCommand(Guid TopUpId, Guid WalletId, long AmountMinor, string Currency)
    : IRequest<ChargePaymentResponse>;