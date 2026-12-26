using AftabShop.Application.Cqrs;

namespace AftabShop.Application.Ordering.Orders.CreateOrder;

/// <summary>
/// ورودی «مورد استفاده»: ساخت سفارش نو.
/// هر Command فقط «داده‌ی لازم» را می‌آورد؛ نه شیء دامنه، نه DbContext، نه HttpContext.
/// </summary>
public sealed record CreateOrderCommand(Guid CustomerId, string CurrencyCode)
    : ICommand<Common.Result<CreateOrderResult>>;

/// <summary>خروجی: تنها چیزی که فراخواننده لازم دارد (شناسه و شماره‌ی سفارش).</summary>
public sealed record CreateOrderResult(Guid OrderId, string Number);
