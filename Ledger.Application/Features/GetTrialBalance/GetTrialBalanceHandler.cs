using Dapper;
using Ledger.Application.Common.Interfaces.Persistence.Data;
using Ledger.Domain;
using MediatR;

namespace Ledger.Application.Features.GetTrialBalance;

public class GetTrialBalanceHandler : IRequestHandler<GetTrialBalanceQuery, TrialBalanceDto>
{
    private readonly IDbConnectionFactory _connectionFactory;

    public GetTrialBalanceHandler(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<TrialBalanceDto> Handle(GetTrialBalanceQuery request, CancellationToken cancellationToken)
    {
        var normalizedCurrency = string.IsNullOrWhiteSpace(request.Currency)
            ? null
            : request.Currency.Trim().ToUpperInvariant();

        const string sql = """
                           SELECT
                               jli.[Currency] AS Currency,
                               CAST(COALESCE(SUM(CASE WHEN jli.[Direction] = N'Debit'  THEN jli.[AmountMinor] ELSE CAST(0 AS BIGINT) END), 0) AS BIGINT) AS TotalDebitsMinor,
                               CAST(COALESCE(SUM(CASE WHEN jli.[Direction] = N'Credit' THEN jli.[AmountMinor] ELSE CAST(0 AS BIGINT) END), 0) AS BIGINT) AS TotalCreditsMinor
                           FROM [dbo].[JournalLineItem] AS jli
                           WHERE (@Currency IS NULL OR jli.[Currency] = @Currency)
                           GROUP BY jli.[Currency]
                           ORDER BY jli.[Currency];
                           """;
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var command = new CommandDefinition(
            sql,
            new
            {
                //Debit = nameof(EntryDirection.Debit),
                //Credit = nameof(EntryDirection.Credit),
                Currency = normalizedCurrency
            },
            cancellationToken: cancellationToken);

        var rows = (await connection.QueryAsync<CurrencyTrialBalanceDto>(command)).AsList();

        return new TrialBalanceDto
        {
            TotalDebitsMinor = rows.Sum(x => x.TotalDebitsMinor),
            TotalCreditsMinor = rows.Sum(x => x.TotalCreditsMinor),
            IsBalanced = rows.All(x => x.IsBalanced),
            ByCurrency = rows
        };
    }
}