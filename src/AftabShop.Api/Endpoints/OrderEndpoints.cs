using AftabShop.Api.Contracts;
using AftabShop.Api.Http;
using AftabShop.Application.Common;
using AftabShop.Application.Ordering.Orders;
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
/// پایانه‌های سفارش.
/// الگوی هر پایانه: بدنه → Command → Handler → نگاشت نتیجه به HTTP.
/// هیچ قاعده‌ی کسب‌وکاری این‌جا نیست و نباید باشد.
/// نکته‌ی .NET 10: از <c>TypedResults</c> استفاده می‌کنیم تا خروجی تایپ‌شده و آزمون‌پذیر باشد.
/// </summary>
public sealed class OrderEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var orders = app.MapGroup("/api/orders").WithTags("سفارش‌ها");

        orders.MapPost("/", async (
                CreateOrderRequest request,
                CreateOrderHandler handler,
                CancellationToken cancellationToken) =>
            {
                var result = await handler.HandleAsync(
                    new CreateOrderCommand(request.CustomerId, request.CurrencyCode), cancellationToken);

                return result.ToHttpResult(value => TypedResults.Created(
                    $"/api/orders/{value.OrderId}",
                    new { orderId = value.OrderId, number = value.Number }));
            })
            .WithName("CreateOrder")
            .WithSummary("ساخت سفارش پیش‌نویس جدید");

        orders.MapGet("/{orderId:guid}", async (
                Guid orderId,
                GetOrderHandler handler,
                CancellationToken cancellationToken) =>
            {
                var result = await handler.HandleAsync(new GetOrderQuery(orderId), cancellationToken);
                return result.ToHttpResult(value => TypedResults.Ok(value));
            })
            .WithName("GetOrder")
            .WithSummary("دریافت سفارش با شناسه");

        orders.MapGet("/", async (
                Guid? customerId,
                GetCustomerOrdersHandler handler,
                CancellationToken cancellationToken) =>
            {
                if (customerId is null)
                    return ResultHttpExtensions.ToProblem(
                        Error.Validation("customer.required", "پارامتر customerId الزامی است."));

                var result = await handler.HandleAsync(new GetCustomerOrdersQuery(customerId.Value), cancellationToken);
                return result.ToHttpResult(value => TypedResults.Ok(value));
            })
            .WithName("GetCustomerOrders")
            .WithSummary("فهرست سفارش‌های یک مشتری");

        orders.MapPost("/{orderId:guid}/lines", async (
                Guid orderId,
                AddOrderLineRequest request,
                AddOrderLineHandler handler,
                CancellationToken cancellationToken) =>
            {
                var result = await handler.HandleAsync(
                    new AddOrderLineCommand(orderId, request.ProductId, request.Quantity), cancellationToken);

                return result.ToHttpResult(value => TypedResults.Ok(value));
            })
            .WithName("AddOrderLine")
            .WithSummary("افزودن کالا به سفارش (قیمت از کاتالوگ خوانده می‌شود)");

        orders.MapPatch("/{orderId:guid}/lines/{productId:guid}", async (
                Guid orderId,
                Guid productId,
                ChangeOrderLineQuantityRequest request,
                ChangeOrderLineQuantityHandler handler,
                CancellationToken cancellationToken) =>
            {
                var result = await handler.HandleAsync(
                    new ChangeOrderLineQuantityCommand(orderId, productId, request.Quantity), cancellationToken);

                return result.ToHttpResult(value => TypedResults.Ok(value));
            })
            .WithName("ChangeOrderLineQuantity")
            .WithSummary("تغییر مقدار یک قلم");

        orders.MapDelete("/{orderId:guid}/lines/{productId:guid}", async (
                Guid orderId,
                Guid productId,
                RemoveOrderLineHandler handler,
                CancellationToken cancellationToken) =>
            {
                var result = await handler.HandleAsync(
                    new RemoveOrderLineCommand(orderId, productId), cancellationToken);

                return result.ToHttpResult();
            })
            .WithName("RemoveOrderLine")
            .WithSummary("حذف یک قلم از سفارش");

        orders.MapPost("/{orderId:guid}/place", async (
                Guid orderId,
                PlaceOrderRequest request,
                PlaceOrderHandler handler,
                CancellationToken cancellationToken) =>
            {
                var result = await handler.HandleAsync(new PlaceOrderCommand(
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
                Guid orderId,
                CancelOrderRequest request,
                CancelOrderHandler handler,
                CancellationToken cancellationToken) =>
            {
                var result = await handler.HandleAsync(
                    new CancelOrderCommand(orderId, request.Reason), cancellationToken);

                return result.ToHttpResult();
            })
            .WithName("CancelOrder")
            .WithSummary("لغو سفارش با دلیل");

        orders.MapPost("/{orderId:guid}/confirm", async (
                Guid orderId, ConfirmOrderHandler handler, CancellationToken cancellationToken) =>
                (await handler.HandleAsync(new ConfirmOrderCommand(orderId), cancellationToken)).ToHttpResult())
            .WithName("ConfirmOrder")
            .WithSummary("تأیید سفارش");

        orders.MapPost("/{orderId:guid}/ship", async (
                Guid orderId, ShipOrderHandler handler, CancellationToken cancellationToken) =>
                (await handler.HandleAsync(new ShipOrderCommand(orderId), cancellationToken)).ToHttpResult())
            .WithName("ShipOrder")
            .WithSummary("ثبت ارسال سفارش");

        orders.MapPost("/{orderId:guid}/deliver", async (
                Guid orderId, DeliverOrderHandler handler, CancellationToken cancellationToken) =>
                (await handler.HandleAsync(new DeliverOrderCommand(orderId), cancellationToken)).ToHttpResult())
            .WithName("DeliverOrder")
            .WithSummary("ثبت تحویل سفارش");
    }
}
