using Payment.Domain;

namespace Payment.Application.Features.ProcessCallback;

public record ProcessCallbackResponse(
    string ProviderEventId,
    Guid PaymentRequestId,
    PaymentStatus Status,
    bool AlreadyProcessed);