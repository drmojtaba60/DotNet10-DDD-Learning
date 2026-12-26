using AftabShop.Application.Abstractions;
using AftabShop.Catalog.Contracts;
using AftabShop.Domain.Ordering.ValueObjects;

namespace AftabShop.Integration;

/// <summary>
/// «لایه‌ی مبدل» (Anti-Corruption Layer) — همان چیزی که مرزها را سالم نگه می‌دارد.
///
/// کار این کلاس فقط ترجمه است:
///   قرارداد کاتالوگ (decimal + string) ──► مدل دامنه‌ی سفارش (Money + Sku + ProductPrice)
///
/// چرا این کلاس در ماژول سفارش نیست؟ چون آن‌گاه ماژول سفارش به کاتالوگ وابسته می‌شد.
/// چرا در کاتالوگ نیست؟ چون کاتالوگ نباید از وجود سفارش باخبر شود.
/// پس در یک پروژه‌ی جدا («Integration») می‌نشیند که تنها جای وابستگی دوطرفه است — و Api آن را سیم‌کشی می‌کند.
///
/// سود عملی: اگر فردا کاتالوگ به یک سرویس جدا (HTTP/gRPC) تبدیل شود، فقط همین کلاس عوض می‌شود؛
/// هیچ خطی از دامنه و اپلیکیشن سفارش تغییر نمی‌کند.
/// </summary>
public sealed class CatalogProductPriceProvider(ICatalogApi catalogApi) : IProductPriceProvider
{
    public async Task<ProductPrice?> FindAsync(Guid productId, Currency currency, CancellationToken cancellationToken = default)
    {
        var price = await catalogApi.GetPriceAsync(productId, currency.Code, cancellationToken);

        if (price is null)
            return null;

        return new ProductPrice(
            price.ProductId,
            Sku.Create(price.Sku),
            price.Title,
            Money.Create(price.Amount, currency));
    }
}
