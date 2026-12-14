using MediatR;

namespace Ledger.Application.Features.GetTrialBalance;

public record GetTrialBalanceQuery(string? Currency = null) : IRequest<TrialBalanceDto>;