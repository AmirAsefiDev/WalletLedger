using Dapper;
using MediatR;
using Wallet.Application.Common.Interfaces.Auth;
using Wallet.Application.Common.Interfaces.Persistence.Data;

namespace Wallet.Application.Features.GetTransactions;

public sealed class GetTransactionsHandler
    : IRequestHandler<GetTransactionsQuery, IReadOnlyList<WalletTransactionDto>>
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly ICurrentUserService _currentUserService;

    public GetTransactionsHandler(
        IDbConnectionFactory connectionFactory,
        ICurrentUserService currentUserService)
    {
        _connectionFactory = connectionFactory;
        _currentUserService = currentUserService;
    }

    public async Task<IReadOnlyList<WalletTransactionDto>> Handle(
        GetTransactionsQuery request,
        CancellationToken cancellationToken)
    {
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);
        var offset = (page - 1) * pageSize;

        const string ownerSql = """
                                SELECT w.[UserId]
                                FROM [dbo].[Wallet] AS w
                                WHERE w.[Id] = @WalletId;
                                """;

        const string txSql = """
                             SELECT
                                 wt.[Id]                   AS Id,
                                 wt.[WalletId]             AS WalletId,
                                 wt.[Type]                 AS Type,
                                 wt.[Status]               AS Status,
                                 wt.[AmountMinor]          AS AmountMinor,
                                 wt.[Currency]             AS Currency,
                                 wt.[CounterpartyWalletId] AS CounterpartyWalletId,
                                 wt.[ReferenceId]          AS ReferenceId,
                                 wt.[CreatedAt]            AS CreatedAt
                             FROM [dbo].[WalletTransaction] AS wt
                             WHERE wt.[WalletId] = @WalletId
                             ORDER BY wt.[CreatedAt] DESC, wt.[Id] DESC
                             OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
                             """;

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var ownerId = await connection.QuerySingleOrDefaultAsync<Guid?>(
            new CommandDefinition(ownerSql, new { request.WalletId }, cancellationToken: cancellationToken));

        if (!ownerId.HasValue)
            throw new KeyNotFoundException("Wallet was not found.");

        if (ownerId.Value != _currentUserService.UserId)
            throw new UnauthorizedAccessException();
        var rows = await connection.QueryAsync<WalletTransactionDto>(
            new CommandDefinition(
                txSql,
                new { request.WalletId, Offset = offset, PageSize = pageSize },
                cancellationToken: cancellationToken));

        return rows.AsList();
    }
}