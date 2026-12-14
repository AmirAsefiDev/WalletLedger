using Dapper;
using MediatR;
using Wallet.Application.Common.Interfaces.Auth;
using Wallet.Application.Common.Interfaces.Persistence.Data;

namespace Wallet.Application.Features.GetBalance;

public sealed class GetBalanceHandler : IRequestHandler<GetBalanceQuery, WalletBalanceDto>
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly ICurrentUserService _currentUserService;

    public GetBalanceHandler(
        IDbConnectionFactory connectionFactory,
        ICurrentUserService currentUserService)
    {
        _connectionFactory = connectionFactory;
        _currentUserService = currentUserService;
    }

    public async Task<WalletBalanceDto> Handle(
        GetBalanceQuery request,
        CancellationToken cancellationToken)
    {
        const string sql = """
                           SELECT
                               w.[Id]                               AS WalletId,
                               w.[UserId]                           AS UserId,
                               w.[Currency]                         AS Currency,
                               w.[BalanceMinor]                     AS BalanceMinor,
                               w.[HeldMinor]                        AS HeldMinor,
                               (w.[BalanceMinor] - w.[HeldMinor])   AS AvailableMinor,
                               w.[UpdatedAt]                        AS UpdatedAt
                           FROM [dbo].[Wallet] AS w
                           WHERE w.[Id] = @WalletId;
                           """;

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var row = await connection.QuerySingleOrDefaultAsync<WalletBalanceRow>(
            new CommandDefinition(sql, new { request.WalletId }, cancellationToken: cancellationToken));

        if (row is null)
            throw new KeyNotFoundException("Wallet was not found.");

        if (row.UserId != _currentUserService.UserId)
            throw new UnauthorizedAccessException();

        return new WalletBalanceDto
        {
            WalletId = row.WalletId,
            Currency = row.Currency,
            BalanceMinor = row.BalanceMinor,
            HeldMinor = row.HeldMinor,
            AvailableMinor = row.AvailableMinor,
            UpdatedAt = row.UpdatedAt
        };
    }

    private sealed record WalletBalanceRow
    {
        public Guid WalletId { get; init; }
        public Guid UserId { get; init; }
        public string Currency { get; init; } = string.Empty;
        public long BalanceMinor { get; init; }
        public long HeldMinor { get; init; }
        public long AvailableMinor { get; init; }
        public DateTimeOffset UpdatedAt { get; init; }
    }
}