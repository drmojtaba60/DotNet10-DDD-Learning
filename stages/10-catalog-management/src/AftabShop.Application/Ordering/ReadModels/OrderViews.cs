namespace AftabShop.Application.Ordering.ReadModels;

// «مدل خواندن» (Read Model): داده‌ی آماده‌ی نمایش، بدون هیچ رفتاری.
// تفاوت بنیادی با DTO مرحله ۰۳: این‌ها با یک کوئری مستقیم از دیتابیس پر می‌شوند،
// نه با بارگذاری Aggregate. نتیجه: گزارش‌ها Aggregate را قفل نمی‌کنند و سریع‌اند.

public sealed record AddressView(
    string Province,
    string City,
    string Street,
    string PostalCode,
    string ReceiverName,
    string PhoneNumber);

public sealed record OrderLineView(
    Guid ProductId,
    string Sku,
    string ProductName,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal);

public sealed record OrderDetailsView(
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
    AddressView? ShippingAddress,
    IReadOnlyList<OrderLineView> Lines);

/// <summary>نمای سبک برای فهرست‌ها؛ فقط ستون‌هایی که در صفحه‌ی «سفارش‌های من» لازم است.</summary>
public sealed record OrderSummaryView(
    Guid Id,
    string Number,
    string Status,
    decimal PayableTotal,
    int TotalItems,
    DateTimeOffset CreatedAt);
