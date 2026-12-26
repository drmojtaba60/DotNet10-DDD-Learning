using AftabShop.SharedKernel.Exceptions;

namespace AftabShop.Domain.Ordering.ValueObjects;

/// <summary>شناسه‌ی نوع‌دار قلم سفارش (موجودیت درون Aggregate سفارش).</summary>
public readonly record struct OrderLineId
{
    private OrderLineId(Guid value) => Value = value;

    public Guid Value { get; }

    public static OrderLineId New() => new(Guid.CreateVersion7());

    public static OrderLineId From(Guid value)
        => value == Guid.Empty
            ? throw new InvariantViolationException("order_line_id.empty", "شناسه‌ی قلم سفارش نمی‌تواند خالی باشد.")
            : new OrderLineId(value);

    public override string ToString() => Value.ToString();
}
