using AftabShop.Catalog.Contracts;

namespace AftabShop.Api.Endpoints;

/// <summary>
/// پایانه‌ی کاتالوگ. نکته‌ی مهم: از «قرارداد عمومی» ماژول (<see cref="ICatalogApi"/>) استفاده می‌کند،
/// نه از DbContext کاتالوگ. بنابراین پایانه‌ی سفارش هرگز نمی‌تواند داده‌ی کاتالوگ را دستکاری کند
/// و مرز ماژول، حتی در لایه‌ی HTTP هم حفظ می‌شود.
/// </summary>
public sealed class CatalogEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/products", async (ICatalogApi catalogApi, CancellationToken cancellationToken) =>
            {
                var products = await catalogApi.ListAsync(cancellationToken);
                return TypedResults.Ok(products);
            })
            .WithTags("کاتالوگ")
            .WithName("GetProducts")
            .WithSummary("فهرست کالاها با قیمت و موجودی");

        app.MapGet("/api/products/{productId:guid}/stock", async (
                Guid productId, ICatalogApi catalogApi, CancellationToken cancellationToken) =>
            {
                var stock = await catalogApi.GetAvailableStockAsync(productId, cancellationToken);
                return TypedResults.Ok(new { productId, availableStock = stock });
            })
            .WithTags("کاتالوگ")
            .WithName("GetProductStock")
            .WithSummary("موجودی یک کالا");
    }
}
