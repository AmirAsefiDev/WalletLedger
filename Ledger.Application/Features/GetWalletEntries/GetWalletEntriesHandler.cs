using Dapper;
using Ledger.Application.Common.Interfaces.Persistence.Data;
using Ledger.Domain;
using MediatR;

namespace Ledger.Application.Features.GetWalletEntries;

public class GetWalletEntriesHandler : IRequestHandler<GetWalletEntriesQuery, IReadOnlyList<WalletLedgerEntryDto>>
{
    private readonly IDbConnectionFactory _connectionFactory;

    public GetWalletEntriesHandler(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<WalletLedgerEntryDto>> Handle(GetWalletEntriesQuery request,
        CancellationToken cancellationToken)
    {
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);
        var offset = (page - 1) * pageSize;

        const string sql = """
                           SELECT
                               jli.[Id]              AS LineItemId,
                               je.[Id]               AS JournalEntryId,
                               la.[Id]               AS LedgerAccountId,
                               la.[Code]             AS AccountCode,
                               je.[ReferenceType]    AS ReferenceType,
                               je.[ReferenceId]      AS ReferenceId,
                               je.[CorrelationId]    AS CorrelationId,
                               je.[Description]      AS Description,
                               jli.[Direction]       AS Direction,
                               jli.[AmountMinor]     AS AmountMinor,
                               jli.[Currency]        AS Currency,
                               je.[PostedAt]         AS PostedAt
                           FROM [dbo].[LedgerAccount] AS la
                           INNER JOIN [dbo].[JournalLineItem] AS jli
                               ON jli.[LedgerAccountId] = la.[Id]
                           INNER JOIN [dbo].[JournalEntry] AS je
                               ON je.[Id] = jli.[JournalEntryId]
                           WHERE la.[Type] = @AccountType
                             AND la.[ExternalAccountId] = @WalletId
                             AND la.[ExternalAccountId] IS NOT NULL
                           ORDER BY je.[PostedAt] DESC, jli.[Id] DESC
                           OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
                           """;
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var command = new CommandDefinition(sql,
            new
            {
                AccountType = nameof(AccountType.Liability),
                request.WalletId,
                Offset = offset,
                PageSize = pageSize
            },
            cancellationToken: cancellationToken);
        var rows = await connection.QueryAsync<WalletLedgerEntryDto>(command);
        return rows.AsList();
    }
}