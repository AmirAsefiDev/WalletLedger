using Ledger.Application.Features.GetTrialBalance;
using Ledger.Application.Features.GetWalletEntries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ledger.API.Controllers;

[Route("api/ledgers")]
[ApiController]
public class LedgerController : ControllerBase
{
    private readonly ISender _sender;

    public LedgerController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("accounts/{walletId:guid}/entries")]
    [ProducesResponseType(typeof(IReadOnlyList<WalletLedgerEntryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<WalletLedgerEntryDto>>> GetWalletEntries(Guid walletId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        if (walletId == Guid.Empty)
            return BadRequest(new { error = "WalletId cannot be empty." });
        var entries = await _sender.Send(new GetWalletEntriesQuery(walletId, page, pageSize),
            cancellationToken);
        return Ok(entries);
    }

    [HttpGet("trial-balance")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(TrialBalanceDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<TrialBalanceDto>> GetTrialBalance(
        [FromQuery] string? currency = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _sender.Send(new GetTrialBalanceQuery(currency), cancellationToken);
        return Ok(result);
    }
}