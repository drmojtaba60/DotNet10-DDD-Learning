using AftabShop.Api.Contracts;
using AftabShop.Api.Http;
using AftabShop.Application.Common;
using AftabShop.Application.Cqrs;
using AftabShop.Application.Ordering.Orders.AddOrderLine;
using AftabShop.Application.Ordering.Orders.CancelOrder;
using AftabShop.Application.Ordering.Orders.ChangeOrderLineQuantity;
using AftabShop.Application.Ordering.Orders.CreateOrder;
using AftabShop.Application.Ordering.Orders.Lifecycle;
using AftabShop.Application.Ordering.Orders.PlaceOrder;
using AftabShop.Application.Ordering.Orders.Queries;
using AftabShop.Application.Ordering.Orders.RemoveOrderLine;

namespace AftabShop.Api.Endpoints;

/// <summary>
/// پایانه‌های سفارش — نسخه‌ی مرحله ۰۶.
/// تفاوت کلیدی با مرحله ۰۵: پایانه دیگر هیچ Handler مشخصی را نمی‌شناسد؛
/// فقط یک پیام به <see cref="ISender"/> می‌دهد. نتیجه:
/// ۱) رفتارهای عرضی (لاگ، اعتبارسنجی) خودکار اعمال می‌شوند؛
/// ۲) افزودن Command جدید، امضای پایانه‌ها را تغییر نمی‌دهد.
/// </summary>
public sealed class OrderEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var orders = app.MapGroup("/api/orders").WithTags("سفارش‌ها");

        orders.MapPost("/", async (CreateOrderRequest request, ISender sender, CancellationToken cancellationToken) =>
            {
                var result = await sender.SendAsync(
                    new CreateOrderCommand(request.CustomerId, request.CurrencyCode), cancellationToken);

                return result.ToHttpResult(value => TypedResults.Created(
                    $"/api/orders/{value.OrderId}",
                    new { orderId = value.OrderId, number = value.Number }));
            })
            .WithName("CreateOrder")
            .WithSummary("ساخت سفارش پیش‌نویس جدید");

        orders.MapGet("/{orderId:guid}", async (Guid orderId, ISender sender, CancellationToken cancellationToken) =>
            {
                var result = await sender.SendAsync(new GetOrderQuery(orderId), cancellationToken);
                return result.ToHttpResult(value => TypedResults.Ok(value));
            })
            .WithName("GetOrder")
            .WithSummary("دریافت سفارش (از مسیر خواندن، بدون بارگذاری Aggregate)");

        orders.MapGet("/", async (Guid? customerId, int? take, ISender sender, CancellationToken cancellationToken) =>
            {
                if (customerId is not null)
                {
                    var byCustomer = await sender.SendAsync(new GetCustomerOrdersQuery(customerId.Value), cancellationToken);
                    return byCustomer.ToHttpResult(value => TypedResults.Ok(value));
                }

                if (take is not null)
                {
                    var recent = await sender.SendAsync(new ListRecentOrdersQuery(take.Value), cancellationToken);
                    return recent.ToHttpResult(value => TypedResults.Ok(value));
                }

                return ResultHttpExtensions.ToProblem(
                    Error.Validation("query.required", "یکی از پارامترهای customerId یا take الزامی است."));
            })
            .WithName("GetOrders")
            .WithSummary("فهرست سفارش‌ها (بر اساس مشتری یا آخرین سفارش‌ها)");

        orders.MapPost("/{orderId:guid}/lines", async (
                Guid orderId, AddOrderLineRequest request, ISender sender, CancellationToken cancellationToken) =>
            {
                var result = await sender.SendAsync(
                    new AddOrderLineCommand(orderId, request.ProductId, request.Quantity), cancellationToken);

                return result.ToHttpResult(value => TypedResults.Ok(value));
            })
            .WithName("AddOrderLine")
            .WithSummary("افزودن کالا به سفارش (قیمت از کاتالوگ خوانده می‌شود)");

        orders.MapPatch("/{orderId:guid}/lines/{productId:guid}", async (
                Guid orderId, Guid productId, ChangeOrderLineQuantityRequest request, ISender sender, CancellationToken cancellationToken) =>
            {
                var result = await sender.SendAsync(
                    new ChangeOrderLineQuantityCommand(orderId, productId, request.Quantity), cancellationToken);

                return result.ToHttpResult(value => TypedResults.Ok(value));
            })
            .WithName("ChangeOrderLineQuantity")
            .WithSummary("تغییر مقدار یک قلم");

        orders.MapDelete("/{orderId:guid}/lines/{productId:guid}", async (
                Guid orderId, Guid productId, ISender sender, CancellationToken cancellationToken) =>
            {
                var result = await sender.SendAsync(new RemoveOrderLineCommand(orderId, productId), cancellationToken);
                return result.ToHttpResult();
            })
            .WithName("RemoveOrderLine")
            .WithSummary("حذف یک قلم از سفارش");

        orders.MapPost("/{orderId:guid}/place", async (
                Guid orderId, PlaceOrderRequest request, ISender sender, CancellationToken cancellationToken) =>
            {
                var result = await sender.SendAsync(new PlaceOrderCommand(
                    orderId,
                    request.Province,
                    request.City,
                    request.Street,
                    request.PostalCode,
                    request.ReceiverName,
                    request.PhoneNumber), cancellationToken);

                return result.ToHttpResult(value => TypedResults.Ok(value));
            })
            .WithName("PlaceOrder")
            .WithSummary("ثبت نهایی سفارش با آدرس تحویل");

        orders.MapPost("/{orderId:guid}/cancel", async (
                Guid orderId, CancelOrderRequest request, ISender sender, CancellationToken cancellationToken) =>
            {
                var result = await sender.SendAsync(new CancelOrderCommand(orderId, request.Reason), cancellationToken);
                return result.ToHttpResult();
            })
            .WithName("CancelOrder")
            .WithSummary("لغو سفارش با دلیل");

        orders.MapPost("/{orderId:guid}/confirm", async (Guid orderId, ISender sender, CancellationToken cancellationToken) =>
                (await sender.SendAsync(new ConfirmOrderCommand(orderId), cancellationToken)).ToHttpResult())
            .WithName("ConfirmOrder")
            .WithSummary("تأیید سفارش");

        orders.MapPost("/{orderId:guid}/ship", async (Guid orderId, ISender sender, CancellationToken cancellationToken) =>
                (await sender.SendAsync(new ShipOrderCommand(orderId), cancellationToken)).ToHttpResult())
            .WithName("ShipOrder")
            .WithSummary("ثبت ارسال سفارش");

        orders.MapPost("/{orderId:guid}/deliver", async (Guid orderId, ISender sender, CancellationToken cancellationToken) =>
                (await sender.SendAsync(new DeliverOrderCommand(orderId), cancellationToken)).ToHttpResult())
            .WithName("DeliverOrder")
            .WithSummary("ثبت تحویل سفارش");
    }
}
