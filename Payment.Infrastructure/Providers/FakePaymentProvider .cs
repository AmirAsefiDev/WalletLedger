using Payment.Application.Common.Interfaces.Infrastructure.Providers;

namespace Payment.Infrastructure.Providers;

public sealed class FakePaymentProvider : IFakePaymentProvider
{
    public Task<string> ChargeAsync(
        Guid topUpId,
        Guid walletId,
        long amountMinor,
        string currency,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult($"fake_ref_{Guid.NewGuid():N}");
    }
}