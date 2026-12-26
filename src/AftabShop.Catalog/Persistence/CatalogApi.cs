using AftabShop.Catalog.Contracts;
using AftabShop.Catalog.Domain;
using Microsoft.EntityFrameworkCore;

namespace AftabShop.Catalog.Persistence;

/// <summary>
/// پیاده‌سازی قرارداد عمومی ماژول. تنها راه دسترسی بیرونی به داده‌ی کاتالوگ.
/// توجه: خروجی، «قرارداد» است؛ هیچ نوع دامنه‌ای (Product, CatalogPrice) به بیرون درز نمی‌کند.
/// </summary>
public sealed class CatalogApi(CatalogDbContext dbContext) : ICatalogApi
{
    public async Task<CatalogProductPrice?> GetPriceAsync(Guid productId, string currencyCode, CancellationToken cancellationToken = default)
    {
        var id = ProductId.From(productId);

        var row = await dbContext.Products
            .AsNoTracking()
            .Where(product => product.Id == id && product.IsActive)
            .Select(product => new { product.Id, product.Sku, product.Title, product.Price })
            .FirstOrDefaultAsync(cancellationToken);

        if (row is null || !string.Equals(row.Price.CurrencyCode, currencyCode, StringComparison.OrdinalIgnoreCase))
            return null;

        return new CatalogProductPrice(
            row.Id.Value,
            row.Sku,
            row.Title,
            row.Price.Amount,
            row.Price.CurrencyCode);
    }

    public async Task<IReadOnlyList<CatalogProductSummary>> ListAsync(CancellationToken cancellationToken = default)
        => await dbContext.Products
            .AsNoTracking()
            .Where(product => product.IsActive)
            .OrderBy(product => product.Title)
            .Select(product => new CatalogProductSummary(
                product.Id.Value,
                product.Sku,
                product.Title,
                product.Price.Amount,
                product.Price.CurrencyCode,
                product.AvailableStock))
            .ToListAsync(cancellationToken);

    public async Task<int> GetAvailableStockAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        var id = ProductId.From(productId);

        return await dbContext.Products
            .AsNoTracking()
            .Where(product => product.Id == id)
            .Select(product => product.AvailableStock)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
