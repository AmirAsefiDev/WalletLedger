namespace Wallet.Application.Features.CreateWallet;

public record CreateWalletResponse(
    Guid WalletId,
    Guid UserId,
    string Currency,
    long BalanceMinor,
    long HeldMinor,
    long AvailableMinor,
    DateTimeOffset CreatedAt);