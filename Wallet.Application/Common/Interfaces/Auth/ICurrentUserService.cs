namespace Wallet.Application.Common.Interfaces.Auth;

public interface ICurrentUserService
{
    Guid UserId { get; }
}