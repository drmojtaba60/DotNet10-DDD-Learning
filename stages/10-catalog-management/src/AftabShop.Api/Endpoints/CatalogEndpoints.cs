using AftabShop.Api.Contracts;
using AftabShop.Api.Http;
using AftabShop.Catalog.Contracts;

namespace AftabShop.Api.Endpoints;

/// <summary>
/// پایانه‌های کاتالوگ.
///
/// دو نکته‌ی مهم مرحله ۱۰:
/// ۱) همه‌ی عملیات از «قرارداد عمومی» ماژول (<see cref="ICatalogApi"/>) می‌گذرند؛
///    هیچ Command یا DbContext کاتالوگ به لایه‌ی HTTP درز نمی‌کند.
/// ۲) مسیرهای نوشتن در یک گروه جدا با سیاست <c>Admin</c> قرار دارند؛ خواندن عمومی است.
///    نتیجه: «مدیریت محصولات» یک قابلیت با مرز مشخص است، نه چند پایانه‌ی پراکنده.
/// </summary>
public sealed class CatalogEndpoints : IEndpoint
{
    /// <summary>نام سیاست مجوز؛ در Program.cs تعریف شده است (نقش Admin).</summary>
    public const string AdminPolicy = "Admin";

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var catalog = app.MapGroup("/api/products").WithTags("کاتالوگ");

        // ---------------- خواندن (عمومی) ----------------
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

        // ---------------- مدیریت محصولات (فقط Admin) ----------------
        var management = app.MapGroup("/api/products")
            .WithTags("مدیریت کاتالوگ")
            .RequireAuthorization(AdminPolicy);

        management.MapGet("/manage", async (ICatalogApi catalogApi, CancellationToken cancellationToken) =>
            {
                var products = await catalogApi.ListAsync(includeInactive: true, cancellationToken);
                return Results.Ok(products);
            })
            .WithName("ManageProducts")
            .WithSummary("فهرست کامل کالاها (شامل کالاهای خارج‌شده از فروش)");

        management.MapPost("/", async (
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
                    $"/api/products/{productId}",
                    new { productId }));
            })
            .WithName("RegisterProduct")
            .WithSummary("ثبت کالای جدید");

        management.MapPatch("/{productId:guid}", async (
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

        management.MapPost("/{productId:guid}/restock", async (
                Guid productId, RestockProductRequest request, ICatalogApi catalogApi, CancellationToken cancellationToken) =>
            {
                var result = await catalogApi.RestockAsync(productId, request.Quantity, cancellationToken);

                return result.ToHttpResult(availableStock => Results.Ok(new { productId, availableStock }));
            })
            .WithName("RestockProduct")
            .WithSummary("شارژ انبار کالا");

        management.MapPost("/{productId:guid}/deactivate", async (
                Guid productId, ICatalogApi catalogApi, CancellationToken cancellationToken) =>
            {
                var result = await catalogApi.DeactivateAsync(productId, cancellationToken);
                return result.ToHttpResult();
            })
            .WithName("DeactivateProduct")
            .WithSummary("خروج کالا از فروش");

        management.MapPost("/{productId:guid}/activate", async (
                Guid productId, ICatalogApi catalogApi, CancellationToken cancellationToken) =>
            {
                var result = await catalogApi.ActivateAsync(productId, cancellationToken);
                return result.ToHttpResult();
            })
            .WithName("ActivateProduct")
            .WithSummary("بازگشت کالا به فروش");
    }
}
