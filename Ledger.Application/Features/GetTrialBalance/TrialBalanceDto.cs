namespace Ledger.Application.Features.GetTrialBalance;

public record TrialBalanceDto
{
    public long TotalDebitsMinor { get; init; }
    public long TotalCreditsMinor { get; init; }
    public bool IsBalanced { get; init; }
    public IReadOnlyList<CurrencyTrialBalanceDto> ByCurrency { get; init; } = [];
}

public record CurrencyTrialBalanceDto
{
    public string Currency { get; init; } = string.Empty;
    public long TotalDebitsMinor { get; init; }
    public long TotalCreditsMinor { get; init; }
    public long DifferenceMinor => TotalDebitsMinor - TotalCreditsMinor;
    public bool IsBalanced => TotalDebitsMinor == TotalCreditsMinor;
}