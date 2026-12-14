namespace Payment.Application.Common.Interfaces.Infrastructure.Providers;

public interface IFakePaymentProvider
{
    Task<string> ChargeAsync(Guid topUpId,
        Guid walletId,
        long amountMinor,
        string currency,
        CancellationToken cancellationToken = default);
}