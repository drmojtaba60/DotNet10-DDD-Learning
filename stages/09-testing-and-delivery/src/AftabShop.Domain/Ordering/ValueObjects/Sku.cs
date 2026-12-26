using System.Text.RegularExpressions;
using AftabShop.SharedKernel.BuildingBlocks;
using AftabShop.SharedKernel.Exceptions;

namespace AftabShop.Domain.Ordering.ValueObjects;

/// <summary>
/// کد کالا (SKU) — نمونه‌ای از «نوع‌دهی به داده‌های ابتدایی» (Primitive Obsession Cure).
/// اگر همه‌جا string بود، هر کسی می‌توانست کد نامعتبر بفرستد؛ این‌جا قالب در یک نقطه تضمین می‌شود.
/// </summary>
public readonly record struct Sku
{
    private static readonly Regex Pattern = new(@"^[A-Z]{3}-\d{4}$", RegexOptions.Compiled, TimeSpan.FromSeconds(1));

    private Sku(string value) => Value = value;

    public string Value { get; }

    public static Sku Create(string value)
    {
        var normalized = Guard.NotNullOrWhiteSpace(value, "sku").ToUpperInvariant();

        return Pattern.IsMatch(normalized)
            ? new Sku(normalized)
            : throw new InvariantViolationException("sku.format", "قالب کد کالا باید مانند ABK-1024 باشد (سه حرف، خط تیره، چهار رقم).");
    }

    public override string ToString() => Value;
}
