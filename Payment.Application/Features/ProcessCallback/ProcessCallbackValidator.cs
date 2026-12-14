using FluentValidation;
using Payment.Domain;

namespace Payment.Application.Features.ProcessCallback;

public sealed class ProcessCallbackValidator : AbstractValidator<ProcessCallbackCommand>
{
    public ProcessCallbackValidator()
    {
        RuleFor(x => x.ProviderEventId)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x)
            .Must(x => (x.PaymentRequestId.HasValue && x.PaymentRequestId.Value != Guid.Empty) ||
                       !string.IsNullOrWhiteSpace(x.ProviderReference))
            .WithMessage("Either PaymentRequestId or ProviderReference must be provided.");

        RuleFor(x => x.ProviderReference)
            .MaximumLength(100)
            .When(x => !string.IsNullOrWhiteSpace(x.ProviderReference));

        RuleFor(x => x.ReportedStatus)
            .Must(status => status is PaymentStatus.Succeeded or PaymentStatus.Failed)
            .WithMessage("ReportedStatus must be Succeeded or Failed.");

        RuleFor(x => x.AmountMinor)
            .GreaterThan(0);
    }
}