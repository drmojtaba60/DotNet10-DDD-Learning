namespace AftabShop.Catalog.Persistence;

/// <summary>
/// «فهرست رویدادهای پردازش‌شده» — قلب idempotency در سمت مصرف‌کننده.
/// چون گذرگاه پیام تضمین «دقیقاً یک‌بار» نمی‌دهد (At-least-once)، مصرف‌کننده باید تکرار را تشخیص دهد.
/// راه‌حل: شناسه‌ی رویداد را در همان تراکنشِ تغییرِ داده ذخیره کن.
/// </summary>
public sealed class ProcessedIntegrationEvent
{
    public Guid EventId { get; set; }

    public string EventName { get; set; } = string.Empty;

    public DateTimeOffset ProcessedOn { get; set; }
}
