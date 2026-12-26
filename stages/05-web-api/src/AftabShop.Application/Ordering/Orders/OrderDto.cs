using AftabShop.Domain.Ordering;

namespace AftabShop.Application.Ordering.Orders;

/// <summary>
/// «شیء انتقال داده» (DTO) خروجی.
/// چرا خود Aggregate را به بیرون نمی‌دهیم؟ چون کلاینت نباید به ساختار داخلی دامنه قفل شود و
/// نباید بتواند متدهای Aggregate را صدا بزند. DTO مرز قرارداد عمومی ماست.
/// </summary>
public sealed record OrderLineDto(
    Guid Id,
    Guid ProductId,
    string Sku,
    string ProductName,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal);

public sealed record AddressDto(
    string Province,
    string City,
    string Street,
    string PostalCode,
    string ReceiverName,
    string PhoneNumber);

public sealed record OrderDto(
    Guid Id,
    string Number,
    Guid CustomerId,
    string Currency,
    string Status,
    decimal Total,
    decimal Discount,
    decimal PayableTotal,
    int TotalItems,
    DateTimeOffset CreatedAt,
    DateTimeOffset? PlacedAt,
    string? CancellationReason,
    AddressDto? ShippingAddress,
    IReadOnlyList<OrderLineDto> Lines)
{
    /// <summary>نگاشت صریح دامنه → DTO. صریح می‌نویسیم تا تغییر مدل دامنه، خطای کامپایل ایجاد کند و از قلم نیفتد.</summary>
    public static OrderDto FromDomain(Order order) => new(
        order.Id.Value,
        order.Number.Value,
        order.CustomerId.Value,
        order.Currency.Code,
        order.Status.ToString(),
        order.Total.Amount,
        order.Discount.Amount,
        order.PayableTotal.Amount,
        order.TotalItems,
        order.CreatedAt,
        order.PlacedAt,
        order.CancellationReason,
        order.ShippingAddress is null
            ? null
            : new AddressDto(
                order.ShippingAddress.Province,
                order.ShippingAddress.City,
                order.ShippingAddress.Street,
                order.ShippingAddress.PostalCode,
                order.ShippingAddress.ReceiverName,
                order.ShippingAddress.PhoneNumber),
        order.Lines
            .Select(line => new OrderLineDto(
                line.Id.Value,
                line.Product.ProductId,
                line.Product.Sku.Value,
                line.Product.Name,
                line.UnitPrice.Amount,
                line.Quantity.Value,
                line.LineTotal.Amount))
            .ToList());
}
