namespace AftabShop.Catalog.Contracts;

/// <summary>خلاصه‌ی کالا برای مصرف‌کننده‌های بیرونی ماژول.</summary>
public sealed record CatalogProductSummary(
    Guid ProductId,
    string Sku,
    string Title,
    decimal PriceAmount,
    string PriceCurrencyCode,
    int AvailableStock);

/// <summary>قیمت کالا از دید بیرون (قرارداد، نه مدل دامنه).</summary>
public sealed record CatalogProductPrice(
    Guid ProductId,
    string Sku,
    string Title,
    decimal Amount,
    string CurrencyCode);

/// <summary>
/// «قرارداد عمومی» Bounded Context کاتالوگ.
/// قاعده‌ی سخت: ماژول‌های دیگر فقط به این قرارداد دسترسی دارند — نه به <c>Product</c>،
/// نه به <c>CatalogDbContext</c>. هرچه این‌جا نباشد، جزئیات داخلی است و آزادانه تغییر می‌کند.
/// </summary>
public interface ICatalogApi
{
    Task<CatalogProductPrice?> GetPriceAsync(Guid productId, string currencyCode, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CatalogProductSummary>> ListAsync(CancellationToken cancellationToken = default);

    Task<int> GetAvailableStockAsync(Guid productId, CancellationToken cancellationToken = default);
}
