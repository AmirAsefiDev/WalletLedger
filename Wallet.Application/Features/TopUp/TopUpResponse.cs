namespace Wallet.Application.Features.TopUp;

public sealed record TopUpResponse(
    Guid WalletId,
    Guid TopUpId,
    Guid PaymentRequestId,
    string ProviderReference,
    string Status);