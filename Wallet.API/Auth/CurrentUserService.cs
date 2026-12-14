using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using Wallet.Application.Common.Interfaces.Auth;

namespace Wallet.API.Auth;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid UserId
    {
        get
        {
            var raw = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(raw, out var userId)
                ? userId
                : throw new UnauthorizedAccessException("Authenticated user ID is missing.");
        }
    }
}