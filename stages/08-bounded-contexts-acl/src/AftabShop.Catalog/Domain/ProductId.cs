using AftabShop.SharedKernel.Exceptions;

namespace AftabShop.Catalog.Domain;

/// <summary>شناسه‌ی کالا در Bounded Context کاتالوگ (نوع‌دار، مستقل از شناسه‌های سفارش).</summary>
public readonly record struct ProductId
{
    private ProductId(Guid value) => Value = value;

    public Guid Value { get; }

    public static ProductId New() => new(Guid.CreateVersion7());

    public static ProductId From(Guid value)
        => value == Guid.Empty
            ? throw new InvariantViolationException("product_id.empty", "شناسه‌ی کالا نمی‌تواند خالی باشد.")
            : new ProductId(value);

    public override string ToString() => Value.ToString();
}
