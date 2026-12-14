using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Wallet.API.Filters;
using Wallet.Application.Features.CreateWallet;
using Wallet.Application.Features.GetBalance;
using Wallet.Application.Features.GetTransactions;

namespace Wallet.API.Controllers;

[Authorize]
[Route("api/wallets")]
[ApiController]
public class WalletsController : ControllerBase
{
    private readonly ISender _sender;

    public WalletsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [ServiceFilter(typeof(IdempotentActionFilter))]
    [ProducesResponseType(typeof(CreateWalletResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<CreateWalletResponse>> CreateWallet(
        [FromBody] CreateWalletCommand command,
        CancellationToken cancellationToken)
    {
        var response = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetBalance), new { walletId = response.WalletId }, response);
    }

    [HttpGet("{walletId:guid}/balance")]
    [ProducesResponseType(typeof(WalletBalanceDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WalletBalanceDto>> GetBalance(
        Guid walletId,
        CancellationToken cancellationToken)
    {
        var response = await _sender.Send(new GetBalanceQuery(walletId), cancellationToken);
        return Ok(response);
    }

    [HttpGet("{walletId:guid}/transactions")]
    [ProducesResponseType(typeof(IReadOnlyList<WalletTransactionDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<WalletTransactionDto>>> GetTransactions(
        Guid walletId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var response = await _sender.Send(
            new GetTransactionsQuery(walletId, page, pageSize),
            cancellationToken);

        return Ok(response);
    }
}