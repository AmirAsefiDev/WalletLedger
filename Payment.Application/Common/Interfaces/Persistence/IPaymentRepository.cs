using Payment.Domain;

namespace Payment.Application.Common.Interfaces.Persistence;

public interface IPaymentRepository
{
    Task<PaymentRequest?> GetByTopUpIdAsync(Guid topUpId, CancellationToken cancellationToken = default);
    void Add(PaymentRequest paymentRequest);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);

    Task<ProviderCallbackLog?> GetCallbackLogByEventIdAsync(string providerEventId,
        CancellationToken cancellationToken = default);

    Task<PaymentRequest?> GetForCallbackAsync(Guid? paymentRequestId, string? providerReference,
        CancellationToken cancellationToken = default);

    void AddCallbackLog(ProviderCallbackLog callbackLog);
    Task<bool> TrySaveCallbackAsync(string providerEventId, CancellationToken cancellationToken = default);
}