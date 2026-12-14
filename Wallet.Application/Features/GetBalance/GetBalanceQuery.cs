using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wallet.Application.Features.GetBalance;

public sealed record GetBalanceQuery(Guid WalletId) : IRequest<WalletBalanceDto>;