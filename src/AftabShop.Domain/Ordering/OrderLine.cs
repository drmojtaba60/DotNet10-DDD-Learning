using AftabShop.SharedKernel.BuildingBlocks;
using AftabShop.Domain.Ordering.ValueObjects;

namespace AftabShop.Domain.Ordering;

/// <summary>
/// قلم سفارش — یک «موجودیت درون Aggregate» (Child Entity).
/// نکته‌ی کلیدی: قلم سفارش از بیرون قابل دسترسی مستقیم نیست؛ Repository فقط برای Aggregate Root است
/// و همه‌ی تغییرات باید از مسیر <see cref="Order"/> انجام شود.
/// </summary>
public sealed class OrderLine : Entity<OrderLineId>
{
    /// <summary>سازنده‌ی خالی برای EF Core؛ موجودیت را ORM از روی ستون‌ها پر می‌کند.</summary>
    private OrderLine() : base(default) { }

    private OrderLine(OrderLineId id, ProductRef product, Money unitPrice, Quantity quantity) : base(id)
    {
        Product = product;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }

    /// <summary>عکس فوری کالا در لحظه‌ی افزودن به سفارش (نه ارجاع زنده به Aggregate کالا).</summary>
    public ProductRef Product { get; private set; } = null!;

    /// <summary>قیمت واحد در لحظه‌ی سفارش؛ قیمت‌های بعدی کالا این قلم را تغییر نمی‌دهد.</summary>
    public Money UnitPrice { get; private set; } = null!;

    public Quantity Quantity { get; private set; }

    /// <summary>مبلغ قلم به‌صورت محاسبه‌شده (Derived) — ذخیره نمی‌شود تا ناسازگاری ممکن نباشد.</summary>
    public Money LineTotal => UnitPrice * Quantity.Value;

    internal static OrderLine Create(ProductRef product, Money unitPrice, Quantity quantity)
        => new(OrderLineId.New(), product, unitPrice, quantity);

    internal void ChangeQuantity(Quantity quantity) => Quantity = quantity;

    internal void IncreaseQuantity(Quantity amount) => Quantity += amount;
}
