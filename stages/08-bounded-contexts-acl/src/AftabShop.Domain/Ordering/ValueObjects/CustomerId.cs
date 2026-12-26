using AftabShop.SharedKernel.Exceptions;

namespace AftabShop.Domain.Ordering.ValueObjects;

/// <summary>شناسه‌ی نوع‌دار مشتری؛ در این Bounded Context فقط یک «ارجاع» به مشتری است، نه موجودیت مشتری.</summary>
public readonly record struct CustomerId
{
    private CustomerId(Guid value) => Value = value;

    public Guid Value { get; }

    public static CustomerId New() => new(Guid.CreateVersion7());

    public static CustomerId From(Guid value)
        => value == Guid.Empty
            ? throw new InvariantViolationException("customer_id.empty", "شناسه‌ی مشتری نمی‌تواند خالی باشد.")
            : new CustomerId(value);

    public override string ToString() => Value.ToString();
}
