namespace Wallet.Application.Features.GetBalance;

public sealed record WalletBalanceDto
{
    public Guid WalletId { get; init; }
    public string Currency { get; init; } = string.Empty;
    public long BalanceMinor { get; init; }
    public long HeldMinor { get; init; }
    public long AvailableMinor { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }
}