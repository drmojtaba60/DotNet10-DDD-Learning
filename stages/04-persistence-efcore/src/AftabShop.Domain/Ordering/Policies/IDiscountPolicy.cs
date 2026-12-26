using AftabShop.Domain.Ordering.ValueObjects;

namespace AftabShop.Domain.Ordering.Policies;

/// <summary>
/// «زمینه‌ی محاسبه‌ی تخفیف» — یک شیء ارزشی کوچک که ورودی سیاست تخفیف است.
/// چرا خودِ <see cref="Order"/> را به سیاست نمی‌دهیم؟ چون سیاست نباید بتواند Aggregate را تغییر دهد؛
/// اصل «کمترین سطح دسترسی» در طراحی دامنه.
/// </summary>
public readonly record struct DiscountContext(
    Money Subtotal,
    int ItemCount,
    CustomerId CustomerId,
    DateOnly Today);

/// <summary>
/// پورت «سیاست تخفیف» (Strategy). دامنه فقط قرارداد را می‌شناسد؛
/// پیاده‌سازی می‌تواند درصدی، پله‌ای، مناسبتی یا حتی مبتنی بر داده‌ی مشتری باشد.
/// </summary>
public interface IDiscountPolicy
{
    /// <summary>نام سیاست؛ در رویدادها و گزارش‌ها ثبت می‌شود تا «چرا این تخفیف داده شد» قابل ردیابی باشد.</summary>
    string Name { get; }

    Money Calculate(DiscountContext context);
}
