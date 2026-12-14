using BuildingBlocks;

namespace Payment.Domain.Common;

public static class Utils
{
    public static string NormalizeAndValidateCurrency(string currency)
    {
        if (string.IsNullOrWhiteSpace(currency))
            throw new DomainException("currency cannot be empty.");
        var normalize = currency.Trim().ToUpperInvariant();
        if (normalize.Length != 3 || !normalize.All(char.IsAsciiLetterUpper))
            throw new DomainException("currency must be only 3-letter uppercase code");
        return normalize;
    }
}