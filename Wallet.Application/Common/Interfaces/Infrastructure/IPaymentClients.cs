namespace Wallet.Application.Common.Interfaces.Infrastructure;

public interface IPaymentClients
{
    Task<PaymentChargeResponse> ChargeAsync(Guid topUpId, Guid userId, Guid walletId, long amountMinor, string currency,
        CancellationToken ct);
}

public sealed record PaymentChargeResponse(
    Guid PaymentRequestId,
    Guid TopUpId,
    Guid WalletId,
    long AmountMinor,
    string Currency,
    string ProviderReference,
    string Status);