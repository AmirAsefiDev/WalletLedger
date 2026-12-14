using Payment.Domain;

namespace Payment.Application.Features.ChargePayment;

public sealed record ChargePaymentResponse(
    Guid PaymentRequestId,
    Guid TopUpId,
    Guid WalletId,
    long AmountMinor,
    string Currency,
    string ProviderReference,
    PaymentStatus Status);