using AftabShop.SharedKernel.Exceptions;

namespace AftabShop.Domain.Ordering.ValueObjects;

/// <summary>
/// شناسه‌ی نوع‌دار سفارش. چرا Guid خام نه؟ چون در امضای متدها، <c>OrderId</c> و <c>CustomerId</c>
/// هر دو Guid هستند و جابه‌جا کردنشان توسط کامپایلر گرفته نمی‌شود. نوع‌دار کردن شناسه‌ها این دسته باگ را حذف می‌کند.
/// </summary>
public readonly record struct OrderId
{
    private OrderId(Guid value) => Value = value;

    public Guid Value { get; }

    /// <summary>تولید شناسه‌ی جدید با Guid نسخه ۷ (زمان‌محور و ایندکس‌پسند).</summary>
    public static OrderId New() => new(Guid.CreateVersion7());

    public static OrderId From(Guid value)
        => value == Guid.Empty
            ? throw new InvariantViolationException("order_id.empty", "شناسه‌ی سفارش نمی‌تواند خالی باشد.")
            : new OrderId(value);

    public override string ToString() => Value.ToString();
}
