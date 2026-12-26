using System.Text.RegularExpressions;
using AftabShop.SharedKernel.BuildingBlocks;
using AftabShop.SharedKernel.Exceptions;

namespace AftabShop.Domain.Ordering.ValueObjects;

/// <summary>
/// شماره‌ی سفارش — شیء ارزشی که «هویت انسانی» سفارش را نشان می‌دهد (آن چیزی که مشتری در تلفن می‌گوید).
/// </summary>
public readonly record struct OrderNumber
{
    private static readonly Regex Pattern = new(@"^ORD-\d{8}-\d{4}$", RegexOptions.Compiled, TimeSpan.FromSeconds(1));

    private OrderNumber(string value) => Value = value;

    public string Value { get; }

    public static OrderNumber Create(string value)
    {
        var normalized = Guard.NotNullOrWhiteSpace(value, "orderNumber").ToUpperInvariant();

        return Pattern.IsMatch(normalized)
            ? new OrderNumber(normalized)
            : throw new InvariantViolationException("order_number.format", "شماره‌ی سفارش باید به شکل ORD-20260101-0001 باشد.");
    }

    /// <summary>ساخت شماره از تاریخ و شماره‌ی ترتیبی روز؛ منطق تولید شماره، یک «سرویس دامنه» است (مرحله ۰۳).</summary>
    public static OrderNumber Generate(DateOnly date, int sequence)
        => Create($"ORD-{date:yyyyMMdd}-{sequence:0000}");

    public override string ToString() => Value;
}
