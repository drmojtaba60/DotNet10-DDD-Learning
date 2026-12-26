using AftabShop.Application.Abstractions;
using AftabShop.Application.Ordering.ReadModels;
using AftabShop.Domain.Ordering;
using AftabShop.Domain.Ordering.Services;
using AftabShop.Domain.Ordering.ValueObjects;

namespace AftabShop.Application.Tests.Fakes;

/// <summary>
/// پیاده‌سازی درون‌حافظه‌ای Repository برای تست.
/// نکته‌ی آموزنده: چون قرارداد Repository کوچک است (فقط ۴ متد)، جانشین‌سازی آن ۲۰ خط است.
/// اگر قرارداد شما ۲۰ متد دارد، نشانه‌ی آن است که مدل را به دیتابیس گره زده‌اید.
/// </summary>
internal sealed class FakeOrderRepository : IOrderRepository
{
    private readonly Dictionary<Guid, Order> _orders = [];

    public int AddCalls { get; private set; }

    public Task<Order?> FindAsync(OrderId id, CancellationToken cancellationToken = default)
        => Task.FromResult(_orders.GetValueOrDefault(id.Value));

    public Task AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        AddCalls++;
        _orders[order.Id.Value] = order;
        return Task.CompletedTask;
    }

    public Task<bool> ExistsByNumberAsync(OrderNumber number, CancellationToken cancellationToken = default)
        => Task.FromResult(_orders.Values.Any(order => order.Number == number));

    public Task<IReadOnlyList<Order>> ListByCustomerAsync(CustomerId customerId, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Order>>(
            _orders.Values.Where(order => order.CustomerId == customerId).ToList());

    public void Seed(Order order) => _orders[order.Id.Value] = order;
}

internal sealed class FakeUnitOfWork : IUnitOfWork
{
    public int SaveCount { get; private set; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SaveCount++;
        return Task.FromResult(1);
    }
}

internal sealed class FakeProductPriceProvider : IProductPriceProvider
{
    private readonly Dictionary<Guid, ProductPrice> _products = [];

    public void Add(Guid productId, string sku, string name, decimal price, Currency? currency = null)
        => _products[productId] = new ProductPrice(
            productId,
            Sku.Create(sku),
            name,
            Money.Create(price, currency ?? Currency.IRR));

    public Task<ProductPrice?> FindAsync(Guid productId, Currency currency, CancellationToken cancellationToken = default)
        => Task.FromResult(_products.TryGetValue(productId, out var product) && product.UnitPrice.Currency == currency
            ? product
            : null);
}

internal sealed class FakeOrderNumberGenerator : IOrderNumberGenerator
{
    private int _sequence;

    public Task<OrderNumber> NextAsync(DateOnly today, CancellationToken cancellationToken = default)
        => Task.FromResult(OrderNumber.Generate(today, ++_sequence));
}

/// <summary>ساعت ثابت: کلید قطعی‌بودن تست‌ها. هیچ تستی به زمان واقعی وابسته نیست.</summary>
internal sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => utcNow;
}

/// <summary>
/// پیاده‌سازی جعلی «سمت خواندن» روی همان داده‌ی Repository.
/// در تست، این کار کاملاً پذیرفتنی است؛ اما در کد واقعی، Read Model از دیتابیس تغذیه می‌شود
/// و Aggregate را بارگذاری نمی‌کند (نگاه کنید به EfOrderReadModel).
/// </summary>
internal sealed class FakeOrderReadModel(FakeOrderRepository repository) : IOrderReadModel
{
    public async Task<OrderDetailsView?> FindAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        var order = await repository.FindAsync(OrderId.From(orderId), cancellationToken);
        return order is null ? null : ToDetails(order);
    }

    public async Task<IReadOnlyList<OrderSummaryView>> ListByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        var orders = await repository.ListByCustomerAsync(CustomerId.From(customerId), cancellationToken);
        return orders.Select(ToSummary).ToList();
    }

    public async Task<IReadOnlyList<OrderSummaryView>> ListRecentAsync(int take, CancellationToken cancellationToken = default)
    {
        var orders = await repository.ListByCustomerAsync(CustomerId.New(), cancellationToken);
        return orders.Take(take).Select(ToSummary).ToList();
    }

    private static OrderSummaryView ToSummary(Order order) => new(
        order.Id.Value,
        order.Number.Value,
        order.Status.ToString(),
        order.PayableTotal.Amount,
        order.TotalItems,
        order.CreatedAt);

    private static OrderDetailsView ToDetails(Order order) => new(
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
            : new AddressView(
                order.ShippingAddress.Province,
                order.ShippingAddress.City,
                order.ShippingAddress.Street,
                order.ShippingAddress.PostalCode,
                order.ShippingAddress.ReceiverName,
                order.ShippingAddress.PhoneNumber),
        order.Lines
            .Select(line => new OrderLineView(
                line.Product.ProductId,
                line.Product.Sku.Value,
                line.Product.Name,
                line.UnitPrice.Amount,
                line.Quantity.Value,
                line.LineTotal.Amount))
            .ToList());
}
