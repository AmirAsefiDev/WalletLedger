using MediatR;
using Payment.Domain;

namespace Payment.Application.Features.ProcessCallback;

public sealed record ProcessCallbackCommand(
    string ProviderEventId,
    Guid? PaymentRequestId,
    string? ProviderReference,
    PaymentStatus ReportedStatus,
    long AmountMinor,
    string RawPayload) : IRequest<ProcessCallbackResponse>;