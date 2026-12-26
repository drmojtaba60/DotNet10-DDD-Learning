using AftabShop.SharedKernel.Exceptions;
using AftabShop.Domain.Ordering.ValueObjects;

namespace AftabShop.Domain.Ordering.Policies;

/// <summary>سیاست «بدون تخفیف» — به‌عنوان مقدار پیش‌فرض (Null Object) تا هیچ‌گاه null چک نکنیم.</summary>
public sealed class NoDiscountPolicy : IDiscountPolicy
{
    public string Name => "none";

    public Money Calculate(DiscountContext context) => Money.Zero(context.Subtotal.Currency);
}

/// <summary>
/// تخفیف درصدی با سقف اختیاری. قاعده‌ی «سقف تخفیف» از جنس قواعد کسب‌وکار است:
/// مدیر فروشگاه می‌گوید «حداکثر ۲۰۰ هزار تومان تخفیف بده، هر چقدر هم که سبد بزرگ باشد».
/// </summary>
public sealed class PercentageDiscountPolicy : IDiscountPolicy
{
    private readonly int _percent;
    private readonly Money? _maxDiscount;

    public PercentageDiscountPolicy(int percent, Money? maxDiscount = null)
    {
        if (percent is < 1 or > 90)
            throw new InvariantViolationException("discount.percent_range", "درصد تخفیف باید بین ۱ و ۹۰ باشد.");

        _percent = percent;
        _maxDiscount = maxDiscount;
    }

    public string Name => $"percentage-{_percent}";

    public Money Calculate(DiscountContext context)
    {
        var raw = Money.Create(
            Math.Round(context.Subtotal.Amount * _percent / 100m, context.Subtotal.Currency.DecimalPlaces, MidpointRounding.AwayFromZero),
            context.Subtotal.Currency);

        if (_maxDiscount is { } cap && cap.Currency == raw.Currency && raw > cap)
            return cap;

        return raw;
    }
}

/// <summary>تخفیف پله‌ای بر اساس تعداد اقلام: مثلاً «۵ قلم یا بیشتر ⇒ ۷٪ تخفیف».</summary>
public sealed class QuantityTierDiscountPolicy : IDiscountPolicy
{
    private readonly int _minimumItems;
    private readonly int _percent;

    public QuantityTierDiscountPolicy(int minimumItems, int percent)
    {
        if (minimumItems < 1)
            throw new InvariantViolationException("discount.tier_items", "حداقل تعداد اقلام برای تخفیف پله‌ای باید دست‌کم ۱ باشد.");

        if (percent is < 1 or > 90)
            throw new InvariantViolationException("discount.percent_range", "درصد تخفیف باید بین ۱ و ۹۰ باشد.");

        _minimumItems = minimumItems;
        _percent = percent;
    }

    public string Name => $"tier-{_minimumItems}-{_percent}";

    public Money Calculate(DiscountContext context)
        => context.ItemCount < _minimumItems
            ? Money.Zero(context.Subtotal.Currency)
            : Money.Create(
                Math.Round(context.Subtotal.Amount * _percent / 100m, context.Subtotal.Currency.DecimalPlaces, MidpointRounding.AwayFromZero),
                context.Subtotal.Currency);
}

/// <summary>
/// ترکیب چند سیاست و انتخاب «بهترین تخفیف برای مشتری».
/// این‌جا الگوی Composite را می‌بینیم: ترکیب، خودش یک سیاست است؛ پس بی‌نهایت قابل تودرتو شدن است.
/// </summary>
public sealed class BestOfDiscountPolicies(params IDiscountPolicy[] policies) : IDiscountPolicy
{
    public string Name => "best-of(" + string.Join('|', policies.Select(policy => policy.Name)) + ")";

    public Money Calculate(DiscountContext context)
    {
        var best = Money.Zero(context.Subtotal.Currency);
        foreach (var policy in policies)
        {
            var candidate = policy.Calculate(context);
            if (candidate > best)
                best = candidate;
        }

        return best;
    }
}
