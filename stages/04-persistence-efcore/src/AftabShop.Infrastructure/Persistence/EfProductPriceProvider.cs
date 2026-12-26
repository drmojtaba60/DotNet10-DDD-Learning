using AftabShop.Application.Abstractions;
using AftabShop.Domain.Ordering.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace AftabShop.Infrastructure.Persistence;

/// <summary>
/// پیاده‌سازی پورت قیمت کالا روی جدول Products.
/// در مرحله ۰۸ همین کلاس جای خود را به یک «لایه‌ی مبدل» (ACL) می‌دهد که با ماژول کاتالوگ
/// صحبت می‌کند؛ اما امضای پورت تغییری نمی‌کند — این سود وارونگی وابستگی است.
/// </summary>
public sealed class EfProductPriceProvider(AftabShopDbContext dbContext) : IProductPriceProvider
{
    public async Task<ProductPrice?> FindAsync(Guid productId, Currency currency, CancellationToken cancellationToken = default)
    {
        var product = await dbContext.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == productId && p.IsActive, cancellationToken);

        if (product is null || !string.Equals(product.PriceCurrency, currency.Code, StringComparison.OrdinalIgnoreCase))
            return null;

        return new ProductPrice(
            product.Id,
            Sku.Create(product.Sku),
            product.Name,
            Money.Create(product.PriceAmount, currency));
    }
}
