using BuildingBlocks;
using MediatR;
using Payment.Application.Common.Interfaces.Infrastructure.Providers;
using Payment.Application.Common.Interfaces.Persistence;
using Payment.Domain;

namespace Payment.Application.Features.ChargePayment;

public class ChargePaymentHandler : IRequestHandler<ChargePaymentCommand, ChargePaymentResponse>
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IFakePaymentProvider _fakePaymentProvider;

    public ChargePaymentHandler(
        IPaymentRepository paymentRepository,
        IFakePaymentProvider fakePaymentProvider)
    {
        _paymentRepository = paymentRepository;
        _fakePaymentProvider = fakePaymentProvider;
    }

    public async Task<ChargePaymentResponse> Handle(ChargePaymentCommand request, CancellationToken cancellationToken)
    {
        var normalizedCurrency = request.Currency.Trim().ToUpperInvariant();

        var existing = await _paymentRepository.GetByTopUpIdAsync(request.TopUpId, cancellationToken);
        if (existing is not null)
        {
            if (existing.WalletId != request.WalletId ||
                existing.AmountMinor != request.AmountMinor ||
                !string.Equals(existing.Currency, normalizedCurrency, StringComparison.Ordinal))
                throw new DomainException("TopUpId already exists with different payment parameters.");

            return new ChargePaymentResponse(
                existing.Id,
                existing.TopUpId,
                existing.WalletId,
                existing.AmountMinor,
                existing.Currency,
                existing.ProviderReference ?? string.Empty,
                existing.Status);
        }

        var paymentRequest = new PaymentRequest(
            request.TopUpId,
            request.WalletId,
            request.AmountMinor,
            normalizedCurrency);

        var providerReference = await _fakePaymentProvider.ChargeAsync(
            paymentRequest.TopUpId,
            paymentRequest.WalletId,
            paymentRequest.AmountMinor,
            paymentRequest.Currency,
            cancellationToken);

        paymentRequest.AttachProviderReference(providerReference);
        _paymentRepository.Add(paymentRequest);
        await _paymentRepository.SaveChangesAsync(cancellationToken);

        return new ChargePaymentResponse(
            paymentRequest.Id,
            paymentRequest.TopUpId,
            paymentRequest.WalletId,
            paymentRequest.AmountMinor,
            paymentRequest.Currency,
            paymentRequest.ProviderReference!,
            paymentRequest.Status);
    }
}