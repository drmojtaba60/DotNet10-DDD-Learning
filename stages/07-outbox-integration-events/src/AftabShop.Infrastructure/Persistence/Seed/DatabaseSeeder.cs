using AftabShop.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;

namespace AftabShop.Infrastructure.Persistence.Seed;

/// <summary>
/// داده‌ی اولیه‌ی کاتالوگ برای اجرای نمونه.
/// در محیط واقعی، کاتالوگ از سیستم مدیریت محصول پر می‌شود؛ این‌جا فقط برای این است که
/// بتوانید API را بدون ورود دستی داده امتحان کنید.
/// </summary>
public static class DatabaseSeeder
{
    public static readonly Guid BookDomainDrivenDesign = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid BookCleanArchitecture = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid BookRefactoring = Guid.Parse("33333333-3333-3333-3333-333333333333");
    public static readonly Guid BookPatterns = Guid.Parse("44444444-4444-4444-4444-444444444444");

    public static async Task SeedAsync(AftabShopDbContext dbContext, CancellationToken cancellationToken = default)
    {
        if (await dbContext.Products.AnyAsync(cancellationToken))
            return;

        dbContext.Products.AddRange(
            new ProductRecord
            {
                Id = BookDomainDrivenDesign,
                Sku = "ABK-1024",
                Name = "طراحی دامنه‌محور به زبان ساده",
                PriceAmount = 450_000m,
                PriceCurrency = "IRR",
            },
            new ProductRecord
            {
                Id = BookCleanArchitecture,
                Sku = "ABK-2048",
                Name = "معماری پاک در .NET",
                PriceAmount = 620_000m,
                PriceCurrency = "IRR",
            },
            new ProductRecord
            {
                Id = BookRefactoring,
                Sku = "ABK-3072",
                Name = "بازآرایی کد",
                PriceAmount = 380_000m,
                PriceCurrency = "IRR",
            },
            new ProductRecord
            {
                Id = BookPatterns,
                Sku = "ABK-4096",
                Name = "الگوهای طراحی دامنه",
                PriceAmount = 55m,
                PriceCurrency = "USD",
            });

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
