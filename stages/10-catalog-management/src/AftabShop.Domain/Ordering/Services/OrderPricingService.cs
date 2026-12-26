using AftabShop.Domain.Ordering.Policies;
using AftabShop.Domain.Ordering.ValueObjects;

namespace AftabShop.Domain.Ordering.Services;

/// <summary>نتیجه‌ی قیمت‌گذاری یک سفارش؛ شیء ارزشی فقط‌خواندنی.</summary>
public readonly record struct PricingQuote(
    Money Subtotal,
    Money Discount,
    Money PayableTotal,
    string PolicyName);

/// <summary>
/// «سرویس دامنه» (Domain Service).
/// چرا این منطق درون <see cref="Order"/> نیست؟ چون محاسبه‌ی تخفیف به یک سیاست بیرونی وابسته است
/// و Aggregate نباید به سرویس‌های تزریق‌شده وابسته شود. سرویس دامنه، عملیاتی است که
/// «مفهومی از دامنه است ولی به‌تنهایی مال یک موجودیت نیست» — دقیقاً همین حالت.
/// سرویس بی‌حالت (Stateless) است و فقط با اشیاء دامنه کار می‌کند.
/// </summary>
public sealed class OrderPricingService(IDiscountPolicy discountPolicy)
{
    public PricingQuote Quote(Order order, DateOnly today)
    {
        var context = new DiscountContext(order.Total, order.TotalItems, order.CustomerId, today);
        var discount = discountPolicy.Calculate(context);

        // هیچ تخفیفی نمی‌تواند از مبلغ اقلام بیشتر شود؛ حتی اگر سیاست اشتباه محاسبه کرده باشد.
        if (discount > order.Total)
            discount = order.Total;

        return new PricingQuote(order.Total, discount, order.Total - discount, discountPolicy.Name);
    }

    /// <summary>محاسبه و اعمال تخفیف روی سفارش (تغییر فقط از مسیر رفتار Aggregate).</summary>
    public PricingQuote ApplyPricing(Order order, DateOnly today, DateTimeOffset now)
    {
        var quote = Quote(order, today);
        order.ApplyDiscount(quote.Discount, now);
        return quote;
    }
}
