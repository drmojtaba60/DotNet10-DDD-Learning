using AftabShop.Application.Common;
using AftabShop.Application.Cqrs;
using AftabShop.Catalog.Application.Products.ChangeProductPrice;
using AftabShop.Catalog.Application.Products.ChangeProductTitle;
using AftabShop.Catalog.Application.Products.ProductActivation;
using AftabShop.Catalog.Application.Products.RegisterProduct;
using AftabShop.Catalog.Application.Products.RestockProduct;
using AftabShop.Catalog.Contracts;
using AftabShop.Catalog.Domain;
using Microsoft.EntityFrameworkCore;

namespace AftabShop.Catalog.Persistence;

/// <summary>
/// پیاده‌سازی قرارداد عمومی ماژول. تنها راه دسترسی بیرونی به داده‌ی کاتالوگ.
/// توجه: خروجی، «قرارداد» است؛ هیچ نوع دامنه‌ای (Product, CatalogPrice) به بیرون درز نمی‌کند.
/// </summary>
public sealed class CatalogApi(CatalogDbContext dbContext, ISender sender) : ICatalogApi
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

    public async Task<IReadOnlyList<CatalogProductSummary>> ListAsync(bool includeInactive = false, CancellationToken cancellationToken = default)
        => await dbContext.Products
            .AsNoTracking()
            .Where(product => includeInactive || product.IsActive)
            .OrderBy(product => product.Title)
            .Select(product => new CatalogProductSummary(
                product.Id.Value,
                product.Sku,
                product.Title,
                product.Price.Amount,
                product.Price.CurrencyCode,
                product.AvailableStock,
                product.IsActive))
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

    // ---------- سمت نوشتن: ترجمه‌ی قرارداد عمومی به Commandهای داخلی ----------
    // نکته‌ی معماری: Commandها هرگز از این ماژول بیرون نمی‌روند؛ فقط قرارداد عمومی دیده می‌شود.
    // Sender هم همان خط لوله‌ی لاگ/اعتبارسنجی مرحله ۰۶ را روی ماژول کاتالوگ اجرا می‌کند.

    public async Task<Result<Guid>> RegisterAsync(RegisterProductInput input, CancellationToken cancellationToken = default)
        => await sender.SendAsync(
            new RegisterProductCommand(input.Sku, input.Title, input.PriceAmount, input.CurrencyCode, input.InitialStock),
            cancellationToken);

    public async Task<Result> ChangePriceAsync(Guid productId, decimal amount, string currencyCode, CancellationToken cancellationToken = default)
        => await sender.SendAsync(new ChangeProductPriceCommand(productId, amount, currencyCode), cancellationToken);

    public async Task<Result> ChangeTitleAsync(Guid productId, string title, CancellationToken cancellationToken = default)
        => await sender.SendAsync(new ChangeProductTitleCommand(productId, title), cancellationToken);

    public async Task<Result<int>> RestockAsync(Guid productId, int quantity, CancellationToken cancellationToken = default)
        => await sender.SendAsync(new RestockProductCommand(productId, quantity), cancellationToken);

    public async Task<Result> DeactivateAsync(Guid productId, CancellationToken cancellationToken = default)
        => await sender.SendAsync(new DeactivateProductCommand(productId), cancellationToken);

    public async Task<Result> ActivateAsync(Guid productId, CancellationToken cancellationToken = default)
        => await sender.SendAsync(new ActivateProductCommand(productId), cancellationToken);

    public async Task<CatalogProductDetails?> FindAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        var id = ProductId.From(productId);

        return await dbContext.Products
            .AsNoTracking()
            .Where(product => product.Id == id)
            .Select(product => new CatalogProductDetails(
                product.Id.Value,
                product.Sku,
                product.Title,
                product.Price.Amount,
                product.Price.CurrencyCode,
                product.AvailableStock,
                product.IsActive))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
