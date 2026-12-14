using MediatR;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Payment.API.Filters;
using Payment.Application.Features.ChargePayment;
using Payment.Application.Features.ProcessCallback;
using Payment.Domain;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using JsonOptions = Microsoft.AspNetCore.Http.Json.JsonOptions;

namespace Payment.API.Controllers;

[ApiController]
[Route("api/payments")]
public sealed class PaymentsController : ControllerBase
{
    private readonly ISender _sender;
    private readonly IOptions<JsonOptions> _jsonOptions;

    public PaymentsController(ISender sender, IOptions<JsonOptions> jsonOptions)
    {
        _sender = sender;
        _jsonOptions = jsonOptions;
    }

    [HttpPost("charge")]
    [ServiceFilter(typeof(IdempotentActionFilter))]
    [ProducesResponseType(typeof(ChargePaymentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ChargePaymentResponse>> Charge(
        [FromBody] ChargePaymentCommand command,
        CancellationToken cancellationToken)
    {
        var response = await _sender.Send(command, cancellationToken);
        return Ok(response);
    }


    [HttpPost("callback")]
    [ProducesResponseType(typeof(ProcessCallbackResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ProcessCallbackResponse>> Callback(
        [FromBody] ProcessCallbackRequest request,
        CancellationToken cancellationToken)
    {
        var rawPayload = JsonSerializer.Serialize(request, _jsonOptions.Value.SerializerOptions);

        var command = new ProcessCallbackCommand(
            request.ProviderEventId,
            request.PaymentRequestId,
            request.ProviderReference,
            request.ReportedStatus,
            request.AmountMinor,
            rawPayload);

        var response = await _sender.Send(command, cancellationToken);
        return Ok(response);
    }
}

public sealed record ProcessCallbackRequest(
    string ProviderEventId,
    Guid? PaymentRequestId,
    string? ProviderReference,
    PaymentStatus ReportedStatus,
    long AmountMinor);