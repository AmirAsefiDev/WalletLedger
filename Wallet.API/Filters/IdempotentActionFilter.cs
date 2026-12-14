using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Options;
using Wallet.Application.Common.Interfaces.Auth;
using Wallet.Infrastructure.Persistence.Context;
using Wallet.Infrastructure.Persistence.Idempotency;
using JsonOptions = Microsoft.AspNetCore.Mvc.JsonOptions;

namespace Wallet.API.Filters;

public class IdempotentActionFilter : IAsyncActionFilter
{
    private readonly WalletDbContext _db;
    private readonly ICurrentUserService _currentUserService;
    private readonly IOptions<JsonOptions> _jsonOptions;

    public IdempotentActionFilter(WalletDbContext db, ICurrentUserService currentUserService,
        IOptions<JsonOptions> jsonOptions)
    {
        _db = db;
        _currentUserService = currentUserService;
        _jsonOptions = jsonOptions;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var ct = context.HttpContext.RequestAborted;
        var userId = _currentUserService.UserId;
        var httpRequest = context.HttpContext.Request;


        if (!httpRequest.Headers.TryGetValue("Idempotency-Key", out var headerValues) ||
            headerValues.Count != 1)
        {
            context.Result = new BadRequestObjectResult(new { error = "Missing or multiple Idempotency-Key header." });
            return;
        }

        var idempotencyKey = headerValues.ToString().Trim();
        if (idempotencyKey.Length > 100)
        {
            context.Result = new BadRequestObjectResult(new { error = "Invalid Idempotency-Key header." });
            return;
        }


        var method = httpRequest.Method.ToUpperInvariant();
        var path = httpRequest.Path.Value?.ToLowerInvariant() ?? string.Empty;
        var operation = $"{method}:{path}";
        httpRequest.Body.Position = 0;
        using var stream = new StreamReader(httpRequest.Body, Encoding.UTF8,
            false, leaveOpen: true);
        var rawBody = await stream.ReadToEndAsync(ct);

        httpRequest.Body.Position = 0;
        var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes($"{operation}:{rawBody}"));
        var requestHash = Convert.ToHexString(hashBytes); // 64-char ASCII hex (matches HasMaxLength(64))


        var idempotencyRecord = await _db.IdempotencyRecords.AsNoTracking().FirstOrDefaultAsync(x =>
            x.Operation == operation && x.UserId == userId && x.Key == idempotencyKey, ct);
        if (idempotencyRecord != null)
        {
            if (!string.Equals(idempotencyRecord.RequestHash, requestHash, StringComparison.Ordinal))
            {
                context.Result = new UnprocessableEntityObjectResult(new
                {
                    error = "Idempotency-Key cannot be reused with a different request payload."
                });
                return;
            }

            context.Result = new ContentResult
            {
                StatusCode = idempotencyRecord.StatusCode,
                ContentType = "application/json",
                Content = idempotencyRecord.ResponseBody
            };
            return;
        }

        //else == null:
        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        var executed = await next();
        try
        {
            var statusCode = (executed.Result as IStatusCodeActionResult)?.StatusCode;
            if (executed.Exception is null && statusCode is >= 200 and < 300)
            {
                var responseBody = executed.Result is ObjectResult { Value: not null } objectResult
                    ? JsonSerializer.Serialize(objectResult.Value, _jsonOptions.Value.JsonSerializerOptions)
                    : string.Empty;
                await _db.IdempotencyRecords.AddAsync(new IdempotencyRecord
                {
                    Id = Guid.NewGuid(),
                    CreatedAtUtc = DateTimeOffset.UtcNow,
                    Operation = operation,
                    ExpiresAtUtc = DateTimeOffset.UtcNow.AddDays(1),
                    RequestHash = requestHash,
                    Key = idempotencyKey,
                    ResponseBody = responseBody,
                    StatusCode = (int)statusCode,
                    UserId = userId
                });
                await _db.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);
            }
            else
            {
                await tx.RollbackAsync(ct);
            }
        }
        catch (DbUpdateException e) when (e.InnerException is SqlException { Number: 2601 or 2627 })
        {
            await tx.RollbackAsync(ct);
            _db.ChangeTracker.Clear();

            executed.Result = new ConflictObjectResult(new
                { error = "Duplicate concurrent request with the same Idempotency-Key" });
        }
    }
}