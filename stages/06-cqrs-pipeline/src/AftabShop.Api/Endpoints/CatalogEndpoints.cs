using AftabShop.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AftabShop.Api.Endpoints;

/// <summary>
/// پایانه‌ی ساده‌ی کاتالوگ برای اینکه بتوانید شناسه‌ی کالاها را برای تست سفارش ببینید.
/// توجه: این یک «کوئری فقط-خواندنی» مستقیم روی جدول است و در مرحله ۰۶ به یک Read Model
/// واقعی (Query Handler تخصصی) تبدیل می‌شود.
/// </summary>
public sealed class CatalogEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/products", async (AftabShopDbContext dbContext, CancellationToken cancellationToken) =>
            {
                var products = await dbContext.Products
                    .AsNoTracking()
                    .Where(product => product.IsActive)
                    .Select(product => new
                    {
                        productId = product.Id,
                        sku = product.Sku,
                        name = product.Name,
                        price = product.PriceAmount,
                        currency = product.PriceCurrency,
                    })
                    .ToListAsync(cancellationToken);

                return TypedResults.Ok(products);
            })
            .WithTags("کاتالوگ")
            .WithName("GetProducts")
            .WithSummary("فهرست کالاهای فعال (برای تست دستی)");
    }
}
