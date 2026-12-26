using AftabShop.SharedKernel.BuildingBlocks;
using AftabShop.SharedKernel.Exceptions;

namespace AftabShop.Catalog.Domain;

/// <summary>
/// قیمت کالا در کاتالوگ.
///
/// توجه کنید که این نوع **عمداً** با <c>Money</c> در Bounded Context سفارش متفاوت است:
/// ۱) مدل کاتالوگ تنها «مبلغ + کد واحد پول» را لازم دارد (نه رفتارهای جمع/تفریق سفارش).
/// ۲) هر Bounded Context حق دارد مدل خودش را داشته باشد؛ «یکسان‌سازی مدل‌ها» خطای رایجی است
///    که به «مدل آنمیک مشترک» (Anemic Shared Model) می‌رسد.
/// ۳) ارتباط بین دو مدل، کار «لایه‌ی مبدل» (ACL) است.
/// </summary>
public sealed class CatalogPrice : ValueObject
{
    private static readonly Dictionary<string, int> CurrencyDecimals = new(StringComparer.OrdinalIgnoreCase)
    {
        ["IRR"] = 0,
        ["USD"] = 2,
        ["EUR"] = 2,
    };

    private CatalogPrice() { }

    private CatalogPrice(decimal amount, string currencyCode)
    {
        Amount = amount;
        CurrencyCode = currencyCode;
    }

    public decimal Amount { get; private set; }

    public string CurrencyCode { get; private set; } = string.Empty;

    public static CatalogPrice Create(decimal amount, string currencyCode)
    {
        var normalizedCode = Guard.NotNullOrWhiteSpace(currencyCode, "currencyCode").ToUpperInvariant();

        if (!CurrencyDecimals.TryGetValue(normalizedCode, out var decimals))
            throw new InvariantViolationException("price.currency", $"واحد پول «{currencyCode}» در کاتالوگ پشتیبانی نمی‌شود.");

        if (amount <= 0)
            throw new InvariantViolationException("price.amount", "قیمت کالا باید بزرگ‌تر از صفر باشد.");

        if (decimal.Round(amount, decimals) != amount)
            throw new InvariantViolationException("price.precision", $"قیمت به {normalizedCode} حداکثر {decimals} رقم اعشار می‌تواند داشته باشد.");

        return new CatalogPrice(amount, normalizedCode);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Amount;
        yield return CurrencyCode;
    }

    public override string ToString() => $"{Amount} {CurrencyCode}";
}
