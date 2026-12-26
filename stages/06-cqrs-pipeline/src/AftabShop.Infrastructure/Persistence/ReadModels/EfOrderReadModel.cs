using AftabShop.Application.Ordering.ReadModels;
using AftabShop.Domain.Ordering;
using AftabShop.Domain.Ordering.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace AftabShop.Infrastructure.Persistence.ReadModels;

/// <summary>
/// پیاده‌سازی «سمت خواندن» با EF Core.
///
/// سه تصمیم مهم:
/// ۱) <c>AsNoTracking</c>: داده‌ی نمایشی نیازی به ردیابی تغییرات ندارد؛ حافظه و CPU کمتری مصرف می‌شود.
/// ۲) هیچ Aggregate ای بازسازی نمی‌شود و هیچ متد دامنه‌ای صدا زده نمی‌شود؛ فقط داده.
/// ۳) پروجکشن دو مرحله‌ای: ابتدا «ردیف‌های خام» (شامل اشیاء ارزشی) از دیتابیس خوانده می‌شوند،
///    سپس در حافظه به «مدل خواندن» تبدیل می‌شوند. چرا؟ چون دسترسی به <c>.Value</c> روی اشیاء ارزشی
///    دارای Value Converter، در Expression Tree به SQL ترجمه نمی‌شود.
///    برای گزارش‌های سنگین‌تر، مسیر درست SQL خام/Dapper است (توضیح در مستند مرحله).
/// </summary>
public sealed class EfOrderReadModel(AftabShopDbContext dbContext) : IOrderReadModel
{
    public async Task<OrderDetailsView?> FindAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        var id = OrderId.From(orderId);

        var row = await dbContext.Orders
            .AsNoTracking()
            .Where(order => order.Id == id)
            .Select(order => new OrderDetailsRow
            {
                Id = order.Id,
                Number = order.Number,
                CustomerId = order.CustomerId,
                Currency = order.Currency,
                Status = order.Status,
                Discount = order.Discount,
                CreatedAt = order.CreatedAt,
                PlacedAt = order.PlacedAt,
                CancellationReason = order.CancellationReason,
                ShipProvince = order.ShippingAddress != null ? order.ShippingAddress.Province : null,
                ShipCity = order.ShippingAddress != null ? order.ShippingAddress.City : null,
                ShipStreet = order.ShippingAddress != null ? order.ShippingAddress.Street : null,
                ShipPostalCode = order.ShippingAddress != null ? order.ShippingAddress.PostalCode : null,
                ShipReceiverName = order.ShippingAddress != null ? order.ShippingAddress.ReceiverName : null,
                ShipPhoneNumber = order.ShippingAddress != null ? order.ShippingAddress.PhoneNumber : null,
                Lines = order.Lines
                    .Select(line => new OrderLineRow
                    {
                        Product = line.Product,
                        UnitPrice = line.UnitPrice,
                        Quantity = line.Quantity,
                    })
                    .ToList(),
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (row is null)
            return null;

        var lines = row.Lines
            .Select(line => new OrderLineView(
                line.Product.ProductId,
                line.Product.Sku.Value,
                line.Product.Name,
                line.UnitPrice.Amount,
                line.Quantity.Value,
                line.UnitPrice.Amount * line.Quantity.Value))
            .ToList();

        var total = lines.Sum(line => line.LineTotal);

        var address = row.ShipCity is null
            ? null
            : new AddressView(
                row.ShipProvince!,
                row.ShipCity,
                row.ShipStreet!,
                row.ShipPostalCode!,
                row.ShipReceiverName!,
                row.ShipPhoneNumber!);

        return new OrderDetailsView(
            row.Id.Value,
            row.Number.Value,
            row.CustomerId.Value,
            row.Currency.Code,
            row.Status.ToString(),
            total,
            row.Discount.Amount,
            total - row.Discount.Amount,
            lines.Sum(line => line.Quantity),
            row.CreatedAt,
            row.PlacedAt,
            row.CancellationReason,
            address,
            lines);
    }

    public async Task<IReadOnlyList<OrderSummaryView>> ListByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        var id = CustomerId.From(customerId);

        var rows = await dbContext.Orders
            .AsNoTracking()
            .Where(order => order.CustomerId == id)
            .OrderByDescending(order => order.CreatedAt)
            .Select(order => new OrderSummaryRow
            {
                Id = order.Id,
                Number = order.Number,
                Status = order.Status,
                Discount = order.Discount,
                CreatedAt = order.CreatedAt,
                Lines = order.Lines
                    .Select(line => new OrderLineAmountRow { UnitPrice = line.UnitPrice, Quantity = line.Quantity })
                    .ToList(),
            })
            .ToListAsync(cancellationToken);

        return rows.Select(ToSummary).ToList();
    }

    public async Task<IReadOnlyList<OrderSummaryView>> ListRecentAsync(int take, CancellationToken cancellationToken = default)
    {
        var rows = await dbContext.Orders
            .AsNoTracking()
            .OrderByDescending(order => order.CreatedAt)
            .Take(take)
            .Select(order => new OrderSummaryRow
            {
                Id = order.Id,
                Number = order.Number,
                Status = order.Status,
                Discount = order.Discount,
                CreatedAt = order.CreatedAt,
                Lines = order.Lines
                    .Select(line => new OrderLineAmountRow { UnitPrice = line.UnitPrice, Quantity = line.Quantity })
                    .ToList(),
            })
            .ToListAsync(cancellationToken);

        return rows.Select(ToSummary).ToList();
    }

    private static OrderSummaryView ToSummary(OrderSummaryRow row)
    {
        var total = row.Lines.Sum(line => line.UnitPrice.Amount * line.Quantity.Value);
        var items = row.Lines.Sum(line => line.Quantity.Value);

        return new OrderSummaryView(
            row.Id.Value,
            row.Number.Value,
            row.Status.ToString(),
            total - row.Discount.Amount,
            items,
            row.CreatedAt);
    }

    // ---- «ردیف‌های خام» فقط برای پروجکشن: خصوصی، بدون رفتار، بدون دانش دامنه ----
    private sealed class OrderDetailsRow
    {
        public OrderId Id { get; set; }
        public OrderNumber Number { get; set; }
        public CustomerId CustomerId { get; set; }
        public Currency Currency { get; set; } = null!;
        public OrderStatus Status { get; set; }
        public Money Discount { get; set; } = null!;
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? PlacedAt { get; set; }
        public string? CancellationReason { get; set; }
        public string? ShipProvince { get; set; }
        public string? ShipCity { get; set; }
        public string? ShipStreet { get; set; }
        public string? ShipPostalCode { get; set; }
        public string? ShipReceiverName { get; set; }
        public string? ShipPhoneNumber { get; set; }
        public List<OrderLineRow> Lines { get; set; } = [];
    }

    private sealed class OrderLineRow
    {
        public ProductRef Product { get; set; } = null!;
        public Money UnitPrice { get; set; } = null!;
        public Quantity Quantity { get; set; }
    }

    private sealed class OrderSummaryRow
    {
        public OrderId Id { get; set; }
        public OrderNumber Number { get; set; }
        public OrderStatus Status { get; set; }
        public Money Discount { get; set; } = null!;
        public DateTimeOffset CreatedAt { get; set; }
        public List<OrderLineAmountRow> Lines { get; set; } = [];
    }

    private sealed class OrderLineAmountRow
    {
        public Money UnitPrice { get; set; } = null!;
        public Quantity Quantity { get; set; }
    }
}
