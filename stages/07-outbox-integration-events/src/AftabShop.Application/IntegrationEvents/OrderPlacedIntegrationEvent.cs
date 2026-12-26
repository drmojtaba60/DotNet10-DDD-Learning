namespace AftabShop.Application.IntegrationEvents;

/// <summary>یک قلم کالا در رویداد یکپارچه‌سازی (قرارداد ساده و صریح، بدون انواع دامنه).</summary>
public sealed record OrderItemPayload(Guid ProductId, int Quantity);

/// <summary>
/// «سفارش ثبت شد» — قرارداد عمومی این Bounded Context با دنیای بیرون.
/// توجه کنید که هیچ نوع دامنه‌ای (<c>Money</c>, <c>Quantity</c>, <c>OrderStatus</c>) در آن نیست:
/// فقط انواع ابتدایی و صریح. این کار «قرارداد را از مدل دامنه جدا می‌کند» و امکان تکامل مستقل می‌دهد.
/// </summary>
public sealed record OrderPlacedIntegrationEvent : IntegrationEvent
{
    /// <summary>سازنده‌ی دامنه‌ای: شناسه‌ی رویداد به‌صورت خودکار تولید می‌شود.</summary>
    public OrderPlacedIntegrationEvent(
        Guid orderId,
        Guid customerId,
        decimal payableTotalAmount,
        string currencyCode,
        IReadOnlyList<OrderItemPayload> items,
        DateTimeOffset occurredOn)
        : this(Guid.CreateVersion7(), orderId, customerId, payableTotalAmount, currencyCode, items, occurredOn)
    {
    }

    /// <summary>
    /// سازنده‌ی کامل، مورد استفاده‌ی بازسازی از Outbox (Deserialization).
    /// با <see cref="JsonConstructorAttribute"/> مشخص می‌کنیم کدام سازنده برای JSON استفاده شود؛
    /// بدون آن، System.Text.Json با دو سازنده‌ی عمومی خطا می‌دهد.
    /// </summary>
    [System.Text.Json.Serialization.JsonConstructor]
    public OrderPlacedIntegrationEvent(
        Guid eventId,
        Guid orderId,
        Guid customerId,
        decimal payableTotalAmount,
        string currencyCode,
        IReadOnlyList<OrderItemPayload> items,
        DateTimeOffset occurredOn) : base(eventId, occurredOn)
    {
        OrderId = orderId;
        CustomerId = customerId;
        PayableTotalAmount = payableTotalAmount;
        CurrencyCode = currencyCode;
        Items = items;
    }

    public Guid OrderId { get; }

    public Guid CustomerId { get; }

    public decimal PayableTotalAmount { get; }

    public string CurrencyCode { get; }

    public IReadOnlyList<OrderItemPayload> Items { get; }
}
