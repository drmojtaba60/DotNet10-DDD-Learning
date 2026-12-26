using AftabShop.SharedKernel.Exceptions;

namespace AftabShop.SharedKernel.BuildingBlocks;

/// <summary>
/// ابزار «نگهبان» (Guard) برای بیان پیش‌شرط‌ها در یک خط و با پیام فارسی یکدست.
/// توجه: Guard فقط کد را کوتاه می‌کند؛ منطق کسب‌وکار هرگز نباید در Guard پنهان شود.
/// </summary>
public static class Guard
{
    public static T NotNull<T>(T? value, string parameterName) where T : class
        => value ?? throw new InvariantViolationException("guard.null", $"مقدار «{parameterName}» نمی‌تواند تهی باشد.");

    public static string NotNullOrWhiteSpace(string? value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvariantViolationException("guard.empty", $"مقدار «{parameterName}» نمی‌تواند خالی باشد.");

        return value.Trim();
    }

    public static decimal NotNegative(decimal value, string parameterName)
        => value >= 0 ? value : throw new InvariantViolationException("guard.negative", $"مقدار «{parameterName}» نمی‌تواند منفی باشد.");

    public static int InRange(int value, int min, int max, string parameterName)
        => value >= min && value <= max
            ? value
            : throw new InvariantViolationException("guard.range", $"مقدار «{parameterName}» باید بین {min} و {max} باشد.");
}
