using AftabShop.Catalog.Domain;
using Microsoft.EntityFrameworkCore;

namespace AftabShop.Catalog.Persistence.Repositories;

/// <summary>
/// پیاده‌سازی مخزن کالا روی همان DbContext ماژول.
/// نکته: بدون <c>AsNoTracking</c> — چون این مخزن برای «نوشتن» است و EF باید Aggregate را ردیابی کند.
/// </summary>
public sealed class EfProductRepository(CatalogDbContext dbContext) : IProductRepository
{
    public async Task<Product?> FindAsync(ProductId id, CancellationToken cancellationToken = default)
        => await dbContext.Products.FirstOrDefaultAsync(product => product.Id == id, cancellationToken);

    public async Task<bool> ExistsBySkuAsync(string sku, CancellationToken cancellationToken = default)
    {
        var normalized = sku.Trim().ToUpperInvariant();

        return await dbContext.Products.AnyAsync(product => product.Sku == normalized, cancellationToken);
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
        => await dbContext.Products.AddAsync(product, cancellationToken);
}
