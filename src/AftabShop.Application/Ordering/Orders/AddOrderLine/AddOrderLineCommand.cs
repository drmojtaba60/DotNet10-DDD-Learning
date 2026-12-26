using AftabShop.Application.Cqrs;

namespace AftabShop.Application.Ordering.Orders.AddOrderLine;

/// <summary>افزودن کالا به سفارش. قیمت از کاتالوگ خوانده می‌شود، نه از کلاینت (جلوی دستکاری قیمت).</summary>
public sealed record AddOrderLineCommand(Guid OrderId, Guid ProductId, int Quantity)
    : ICommand<Common.Result<AddOrderLineResult>>;

public sealed record AddOrderLineResult(decimal UnitPrice, int Quantity, decimal Total, decimal Discount, decimal PayableTotal);
