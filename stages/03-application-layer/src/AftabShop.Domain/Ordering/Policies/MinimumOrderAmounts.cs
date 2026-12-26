using AftabShop.Domain.Ordering.ValueObjects;

namespace AftabShop.Domain.Ordering.Policies;

/// <summary>
/// حداقل مبلغ مجاز سفارش، به تفکیک واحد پول.
/// در این مرحله مقادیر «ثابت دامنه» هستند؛ اگر بعداً مدیر فروشگاه بتواند آن‌ها را از پنل تغییر دهد،
/// همین کلاس به یک «سرویس دامنه با پورت» تبدیل می‌شود (بدون آن‌که قواعد سفارش تغییر کنند).
/// </summary>
public static class MinimumOrderAmounts
{
    private static readonly Dictionary<string, decimal> Amounts = new(StringComparer.OrdinalIgnoreCase)
    {
        [Currency.IRR.Code] = 300_000m,
        [Currency.USD.Code] = 5m,
        [Currency.EUR.Code] = 5m,
    };

    public static Money For(Currency currency)
        => Money.Create(Amounts.TryGetValue(currency.Code, out var amount) ? amount : 0m, currency);
}
