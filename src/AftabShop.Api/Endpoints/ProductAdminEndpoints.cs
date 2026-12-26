using AftabShop.Api.Auth;
using AftabShop.Api.Contracts;
using AftabShop.Api.Http;
using AftabShop.Catalog.Contracts;

namespace AftabShop.Api.Endpoints;

/// <summary>
/// پایانه‌های <b>مدیریت محصولات</b> — همه زیر <c>/api/admin/products</c> و همه با سیاست
/// <see cref="AuthorizationPolicies.Admin"/>.
///
/// دو قاعده‌ی این فایل:
/// ۱) هر پایانه فقط با «قرارداد عمومی» ماژول (<see cref="ICatalogApi"/>) حرف می‌زند؛
///    هیچ Command یا DbContext کاتالوگ به لایه‌ی HTTP درز نمی‌کند.
/// ۲) خطا با <c>Result</c> برمی‌گردد و همین‌جا به ProblemDetails ترجمه می‌شود؛ نه استثنا، نه try/catch.
/// </summary>
public sealed class ProductAdminEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var admin = app.MapGroup("/api/admin/products")
            .WithTags("مدیریت کاتالوگ")
            .RequireAuthorization(AuthorizationPolicies.Admin);

        admin.MapGet("/", async (ICatalogApi catalogApi, CancellationToken cancellationToken) =>
            {
                var products = await catalogApi.ListAsync(includeInactive: true, cancellationToken);
                return Results.Ok(products);
            })
            .WithName("ListProductsForAdmin")
            .WithSummary("فهرست کامل کالاها (شامل کالاهای خارج‌شده از فروش)");

        admin.MapGet("/{productId:guid}", async (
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
            .WithName("GetProductForAdmin")
            .WithSummary("جزئیات کالا برای صفحه‌ی مدیریت");

        admin.MapPost("/", async (
                RegisterProductRequest request, ICatalogApi catalogApi, CancellationToken cancellationToken) =>
            {
                var result = await catalogApi.RegisterAsync(
                    new RegisterProductInput(
                        request.Sku,
                        request.Title,
                        request.PriceAmount,
                        request.CurrencyCode,
                        request.InitialStock),
                    cancellationToken);

                return result.ToHttpResult(productId => Results.Created(
                    $"/api/admin/products/{productId}",
                    new { productId }));
            })
            .WithName("RegisterProduct")
            .WithSummary("ثبت کالای جدید");

        admin.MapPatch("/{productId:guid}", async (
                Guid productId, UpdateProductRequest request, ICatalogApi catalogApi, CancellationToken cancellationToken) =>
            {
                if (string.IsNullOrWhiteSpace(request.Title) && request.PriceAmount is null)
                    return Results.Problem(
                        title: "ورودی نامعتبر است",
                        detail: "دست‌کم یکی از فیلدهای Title یا PriceAmount باید ارسال شود.",
                        statusCode: StatusCodes.Status400BadRequest,
                        extensions: new Dictionary<string, object?> { ["code"] = "product.nothing_to_update" });

                if (!string.IsNullOrWhiteSpace(request.Title))
                {
                    var titleResult = await catalogApi.ChangeTitleAsync(productId, request.Title, cancellationToken);

                    if (titleResult.IsFailure)
                        return titleResult.ToProblem();
                }

                if (request.PriceAmount is { } amount)
                {
                    var priceResult = await catalogApi.ChangePriceAsync(
                        productId, amount, request.CurrencyCode ?? "IRR", cancellationToken);

                    if (priceResult.IsFailure)
                        return priceResult.ToProblem();
                }

                return Results.NoContent();
            })
            .WithName("UpdateProduct")
            .WithSummary("ویرایش عنوان و/یا قیمت کالا");

        admin.MapPost("/{productId:guid}/restock", async (
                Guid productId, RestockProductRequest request, ICatalogApi catalogApi, CancellationToken cancellationToken) =>
            {
                var result = await catalogApi.RestockAsync(productId, request.Quantity, cancellationToken);

                return result.ToHttpResult(availableStock => Results.Ok(new { productId, availableStock }));
            })
            .WithName("RestockProduct")
            .WithSummary("شارژ انبار کالا");

        admin.MapPost("/{productId:guid}/deactivate", async (
                Guid productId, ICatalogApi catalogApi, CancellationToken cancellationToken) =>
            {
                var result = await catalogApi.DeactivateAsync(productId, cancellationToken);
                return result.ToHttpResult();
            })
            .WithName("DeactivateProduct")
            .WithSummary("خروج کالا از فروش");

        admin.MapPost("/{productId:guid}/activate", async (
                Guid productId, ICatalogApi catalogApi, CancellationToken cancellationToken) =>
            {
                var result = await catalogApi.ActivateAsync(productId, cancellationToken);
                return result.ToHttpResult();
            })
            .WithName("ActivateProduct")
            .WithSummary("بازگشت کالا به فروش");
    }
}
