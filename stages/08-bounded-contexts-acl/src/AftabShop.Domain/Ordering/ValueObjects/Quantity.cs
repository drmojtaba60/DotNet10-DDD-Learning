using AftabShop.SharedKernel.Exceptions;

namespace AftabShop.Domain.Ordering.ValueObjects;

/// <summary>
/// «مقدار» یک شیء ارزشی با ناوردای روشن: هرگز کمتر از ۱ و بیشتر از سقف مجاز نیست.
/// به‌جای int خام از این نوع استفاده می‌کنیم تا «مقدار سفارش» نتواند بی‌صدا صفر یا منفی شود.
/// </summary>
public readonly record struct Quantity
{
    /// <summary>سقف مقدار هر قلم؛ یک قانون کسب‌وکار است، نه محدودیت فنی.</summary>
    public const int MaxPerLine = 1_000;

    private Quantity(int value) => Value = value;

    public int Value { get; }

    public static Quantity Create(int value)
    {
        if (value < 1)
            throw new InvariantViolationException("quantity.min", "مقدار هر قلم باید دست‌کم ۱ باشد.");

        if (value > MaxPerLine)
            throw new InvariantViolationException("quantity.max", $"مقدار هر قلم حداکثر {MaxPerLine} عدد است.");

        return new Quantity(value);
    }

    public static Quantity operator +(Quantity left, Quantity right)
    {
        var total = left.Value + right.Value;
        if (total > MaxPerLine)
            throw new BusinessRuleViolationException("quantity.overflow", $"مقدار هر قلم حداکثر {MaxPerLine} عدد است.");

        return new Quantity(total);
    }

    public override string ToString() => Value.ToString();
}
