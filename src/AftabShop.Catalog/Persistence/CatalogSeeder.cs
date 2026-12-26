using AftabShop.Catalog.Domain;
using Microsoft.EntityFrameworkCore;

namespace AftabShop.Catalog.Persistence;

/// <summary>داده‌ی اولیه‌ی کاتالوگ (فقط اگر خالی باشد).</summary>
public static class CatalogSeeder
{
    public static readonly Guid BookDomainDrivenDesign = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid BookCleanArchitecture = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid BookRefactoring = Guid.Parse("33333333-3333-3333-3333-333333333333");
    public static readonly Guid BookPatterns = Guid.Parse("44444444-4444-4444-4444-444444444444");

    public static async Task SeedAsync(CatalogDbContext dbContext, CancellationToken cancellationToken = default)
    {
        if (await dbContext.Products.AnyAsync(cancellationToken))
            return;

        var now = DateTimeOffset.UtcNow;

        dbContext.Products.AddRange(
            Create(BookDomainDrivenDesign, "ABK-1024", "طراحی دامنه‌محور به زبان ساده", 450_000m, 12, now),
            Create(BookCleanArchitecture, "ABK-2048", "معماری پاک در .NET", 620_000m, 8, now),
            Create(BookRefactoring, "ABK-3072", "بازآرایی کد", 380_000m, 20, now),
            Create(BookPatterns, "ABK-4096", "الگوهای طراحی دامنه", 55m, "USD", 5, now));

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static Product Create(Guid id, string sku, string title, decimal amount, int stock, DateTimeOffset now)
        => CreateWithId(id, sku, title, CatalogPrice.Create(amount, "IRR"), stock, now);

    private static Product Create(Guid id, string sku, string title, decimal amount, string currency, int stock, DateTimeOffset now)
        => CreateWithId(id, sku, title, CatalogPrice.Create(amount, currency), stock, now);

    /// <summary>
    /// برای داده‌ی نمونه، شناسه‌ی ثابت لازم است (تا کلاینت بتواند از آن استفاده کند).
    /// پس از مسیر عادی دامنه استفاده می‌کنیم و سپس شناسه را با Reflection جایگزین می‌کنیم — یک استثنای
    /// مستندشده فقط برای Seeder؛ در کد اصلی هرگز چنین کاری نمی‌کنیم.
    /// </summary>
    private static Product CreateWithId(Guid id, string sku, string title, CatalogPrice price, int stock, DateTimeOffset now)
    {
        var product = Product.Register(sku, title, price, stock, now);
        typeof(Product).GetProperty(nameof(Product.Id))!.SetValue(product, ProductId.From(id));
        product.ClearDomainEvents();
        return product;
    }
}
