using AftabShop.Catalog.Contracts;

namespace AftabShop.Api.Endpoints;

/// <summary>
/// پایانه‌های <b>خواندن</b> کاتالوگ — عمومی و بدون توکن.
///
/// تقسیم مسیرها (مرحله ۱۰، بازبینی‌شده): خواندن زیر <c>/api/products</c> و نوشتن زیر
/// <c>/api/admin/products</c> (فایل <see cref="ProductAdminEndpoints"/>).
/// چرا مسیر جدا و نه فقط سیاست جدا؟ چون «چه کسی می‌تواند» و «چه چیزی هست» دو پرسش جداست:
/// با نگاه به URL، مرز امنیتی سیستم خوانا می‌شود — بدون خواندن کد.
/// </summary>
public sealed class CatalogEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var catalog = app.MapGroup("/api/products").WithTags("کاتالوگ");

        catalog.MapGet("/", async (ICatalogApi catalogApi, CancellationToken cancellationToken) =>
            {
                var products = await catalogApi.ListAsync(includeInactive: false, cancellationToken);
                return Results.Ok(products);
            })
            .AllowAnonymous()
            .WithName("GetProducts")
            .WithSummary("فهرست کالاهای فعال با قیمت و موجودی");

        catalog.MapGet("/{productId:guid}", async (
                Guid productId, ICatalogApi catalogApi, CancellationToken cancellationToken) =>
            {
                var product = await catalogApi.FindAsync(productId, cancellationToken);

                return product is null
                    ? Results.Problem(
                        title: "منبع یافت نشد",
                        detail: $"کالایی با شناسه‌ی {productId} یافت نشد.",
                        statusCode: StatusCodes.Status404NotFound,
                        extensions: new Dictionary<string, object?> { ["code"] = "product.not_found" })
                    : Results.Ok(product);
            })
            .AllowAnonymous()
            .WithName("GetProduct")
            .WithSummary("جزئیات یک کالا");

        catalog.MapGet("/{productId:guid}/stock", async (
                Guid productId, ICatalogApi catalogApi, CancellationToken cancellationToken) =>
            {
                var stock = await catalogApi.GetAvailableStockAsync(productId, cancellationToken);
                return Results.Ok(new { productId, availableStock = stock });
            })
            .AllowAnonymous()
            .WithName("GetProductStock")
            .WithSummary("موجودی یک کالا");
    }
}
