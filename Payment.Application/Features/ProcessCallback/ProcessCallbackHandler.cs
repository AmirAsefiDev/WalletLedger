using BuildingBlocks;
using Contracts.Events;
using MediatR;
using Payment.Application.Common.Interfaces.Infrastructure;
using Payment.Application.Common.Interfaces.Persistence;
using Payment.Domain;

namespace Payment.Application.Features.ProcessCallback;

public sealed class ProcessCallbackHandler : IRequestHandler<ProcessCallbackCommand, ProcessCallbackResponse>
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IIntegrationEventPublisher _eventPublisher;

    public ProcessCallbackHandler(IPaymentRepository paymentRepository, IIntegrationEventPublisher eventPublisher)
    {
        _paymentRepository = paymentRepository;
        _eventPublisher = eventPublisher;
    }

    public async Task<ProcessCallbackResponse> Handle(
        ProcessCallbackCommand request,
        CancellationToken cancellationToken)
    {
        var eventId = request.ProviderEventId.Trim();
        var providerRef = string.IsNullOrWhiteSpace(request.ProviderReference)
            ? null
            : request.ProviderReference.Trim();
        var existingLog = await _paymentRepository.GetCallbackLogByEventIdAsync(eventId, cancellationToken);
        if (existingLog is not null)
            return new ProcessCallbackResponse(
                existingLog.ProviderEventId,
                existingLog.PaymentRequestId,
                existingLog.ReportedStatus,
                true);

        // 2. Load tracked PaymentRequest (RowVersion + state tracked by EF)
        var paymentRequest = await _paymentRepository.GetForCallbackAsync(
            request.PaymentRequestId,
            providerRef,
            cancellationToken);
        if (paymentRequest is null) throw new KeyNotFoundException("PaymentRequest was not found.");

        if (providerRef is not null &&
            !string.IsNullOrWhiteSpace(paymentRequest.ProviderReference) &&
            !string.Equals(paymentRequest.ProviderReference, providerRef, StringComparison.Ordinal))
            throw new DomainException("ProviderReference does not match the PaymentRequest.");
        // 3. Amount verification
        if (request.AmountMinor != paymentRequest.AmountMinor)
            throw new DomainException(
                $"Callback amount ({request.AmountMinor}) does not match PaymentRequest amount ({paymentRequest.AmountMinor}).");
        if (request.ReportedStatus == PaymentStatus.Succeeded)
        {
            var effectiveRef = providerRef ?? paymentRequest.ProviderReference
                ?? throw new DomainException("ProviderReference is required to mark payment succeeded.");
            paymentRequest.MarkSucceeded(effectiveRef);
        }
        else
        {
            paymentRequest.MarkFailed(providerRef);
        }

        var callbackLog = new ProviderCallbackLog(
            eventId,
            paymentRequest.Id,
            request.ReportedStatus,
            request.AmountMinor,
            request.RawPayload);
        _paymentRepository.AddCallbackLog(callbackLog);

        //publish events
        if (paymentRequest.Status == PaymentStatus.Succeeded)
            await _eventPublisher.PublishAsync(new PaymentSucceeded(paymentRequest.Id, paymentRequest.TopUpId,
                paymentRequest.WalletId, paymentRequest.AmountMinor, paymentRequest.Currency, eventId, Guid.NewGuid(),
                DateTimeOffset.UtcNow), cancellationToken);
        else
            await _eventPublisher.PublishAsync(new PaymentFailed(paymentRequest.Id, paymentRequest.TopUpId,
                paymentRequest.WalletId, "Payment failed because payment provider was unreachable or network issues",
                Guid.NewGuid(), DateTimeOffset.UtcNow), cancellationToken);

        // 5. Handle 2ms concurrent duplicate webhook (2601/2627 on ProviderEventId)
        var saved = await _paymentRepository.TrySaveCallbackAsync(eventId, cancellationToken);
        if (!saved)
            return new ProcessCallbackResponse(
                eventId,
                paymentRequest.Id,
                request.ReportedStatus,
                true);

        return new ProcessCallbackResponse(
            eventId,
            paymentRequest.Id,
            paymentRequest.Status,
            false);
    }
}