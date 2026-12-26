using AftabShop.Domain.Ordering.ValueObjects;

namespace AftabShop.Application.Abstractions;

/// <summary>عکس فوری اطلاعات لازم از کالا، در لحظه‌ی افزودن به سفارش.</summary>
public sealed record ProductPrice(Guid ProductId, Sku Sku, string Name, Money UnitPrice);

/// <summary>
/// پورت دسترسی به قیمت و مشخصات کالا.
/// در Bounded Context «سفارش»، کالا فقط یک «ارجاع + قیمت» است؛ اما این داده در BC دیگری زندگی می‌کند.
/// این پورت همان «لایه‌ی مبدل» (Anti-Corruption Layer) است: سفارش، مدل کاتالوگ را نمی‌شناسد.
/// در مرحله ۰۸ همین پورت با یک ACL واقعی روی ماژول کاتالوگ پیاده می‌شود.
/// </summary>
public interface IProductPriceProvider
{
    Task<ProductPrice?> FindAsync(Guid productId, Currency currency, CancellationToken cancellationToken = default);
}
