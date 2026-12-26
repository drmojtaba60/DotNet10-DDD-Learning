using AftabShop.SharedKernel.Exceptions;

namespace AftabShop.Domain.Ordering.ValueObjects;

/// <summary>
/// واحد پول به‌عنوان یک شیء ارزشی «مجموعه‌ی بسته» (Closed Set).
/// چون تنها تعداد محدودی واحد پول معتبر داریم، سازنده خصوصی است و نمونه‌ها از پیش ساخته می‌شوند؛
/// این کار جلوی «رشد نامحدود مقادیر نامعتبر» را می‌گیرد.
/// نکته‌ی دامنه‌ای ایرانی: ریال صفر رقم اعشار دارد و دلار دو رقم؛ همین یک تفصیل کوچک،
/// کل محاسبات مبلغ را از باگ‌های گردکردن نجات می‌دهد.
/// </summary>
public sealed record Currency
{
    public static readonly Currency IRR = new("IRR", "ریال", 0);
    public static readonly Currency USD = new("USD", "دلار", 2);
    public static readonly Currency EUR = new("EUR", "یورو", 2);

    private static readonly Dictionary<string, Currency> Registry =
        new(StringComparer.OrdinalIgnoreCase)
        {
            [IRR.Code] = IRR,
            [USD.Code] = USD,
            [EUR.Code] = EUR,
        };

    private Currency(string code, string symbol, int decimalPlaces)
    {
        Code = code;
        Symbol = symbol;
        DecimalPlaces = decimalPlaces;
    }

    /// <summary>کد ISO 4217 واحد پول؛ مثل <c>IRR</c>.</summary>
    public string Code { get; }

    /// <summary>نماد نمایشی برای پیام‌های کاربر.</summary>
    public string Symbol { get; }

    /// <summary>تعداد ارقام اعشار مجاز (ریال: ۰، دلار: ۲).</summary>
    public int DecimalPlaces { get; }

    public static Currency FromCode(string code)
        => Registry.TryGetValue(code ?? string.Empty, out var currency)
            ? currency
            : throw new InvariantViolationException("currency.unknown", $"واحد پول «{code}» پشتیبانی نمی‌شود.");

    public static IReadOnlyCollection<Currency> All => Registry.Values;

    public override string ToString() => Code;
}
