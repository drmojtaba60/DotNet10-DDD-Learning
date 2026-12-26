namespace AftabShop.Catalog.Domain;

/// <summary>
/// «مخزن» Aggregate کالا — قرارداد در دامنه، پیاده‌سازی در زیرساخت.
/// همان قاعده‌های مرحله ۰۳: هیچ <c>IQueryable</c> برنمی‌گردانیم و برای هر Aggregate فقط یک مخزن داریم.
/// این قرارداد به مرحله ۱۰ اضافه شد، چون تا پیش از آن کاتالوگ فقط «خواندنی» بود و
/// مسیر نوشتن (ثبت/ویرایش/شارژ) وجود نداشت.
/// </summary>
public interface IProductRepository
{
    Task<Product?> FindAsync(ProductId id, CancellationToken cancellationToken = default);

    /// <summary>بررسی یکتایی کد کالا؛ قاعده‌ی «کد کالا یکتاست» پیش از ثبت بررسی می‌شود.</summary>
    Task<bool> ExistsBySkuAsync(string sku, CancellationToken cancellationToken = default);

    Task AddAsync(Product product, CancellationToken cancellationToken = default);
}
