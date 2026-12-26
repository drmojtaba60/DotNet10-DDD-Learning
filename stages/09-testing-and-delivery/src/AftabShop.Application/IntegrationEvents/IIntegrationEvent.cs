namespace AftabShop.Application.IntegrationEvents;

/// <summary>
/// «رویداد یکپارچه‌سازی» (Integration Event): خبری که از مرز Bounded Context بیرون می‌رود.
///
/// تفاوت بنیادی با رویداد دامنه:
/// ┌────────────────────┬──────────────────────────────┬──────────────────────────────┐
/// │                      │ رویداد دامنه                 │ رویداد یکپارچه‌سازی          │
/// ├────────────────────┼──────────────────────────────┼──────────────────────────────┤
/// │ دامنه‌ی کاربرد        │ درون یک Bounded Context      │ بین Bounded Contextها        │
/// │ زمان انتشار          │ درون تراکنش                  │ پس از Commit (با Outbox)     │
/// │ قرارداد              │ می‌تواند تغییر کند            │ قرارداد عمومی و پایدار       │
/// │ مصرف‌کننده            │ همان تیم/همان مدل             │ تیم دیگر/سیستم دیگر          │
/// └────────────────────┴──────────────────────────────┴──────────────────────────────┘
/// نکته‌ی مهم: هرگز رویداد دامنه را «مستقیم» به بیرون نفرستید؛ چون مدل داخلی شما
/// قرارداد عمومی دیگران می‌شود و دیگر نمی‌توانید آزادانه تغییرش بدهید.
/// </summary>
public interface IIntegrationEvent
{
    Guid EventId { get; }

    DateTimeOffset OccurredOn { get; }

    string EventName { get; }
}

/// <summary>پیاده‌سازی پایه: تغییرناپذیر، با شناسه‌ی یکتا برای idempotency در سمت مصرف‌کننده.</summary>
public abstract record IntegrationEvent : IIntegrationEvent
{
    protected IntegrationEvent(DateTimeOffset occurredOn)
        : this(Guid.CreateVersion7(), occurredOn)
    {
    }

    /// <summary>
    /// سازنده‌ی دوم: شناسه از بیرون می‌آید.
    /// چرا لازم است؟ چون هنگام بازخوانی پیام از جدول Outbox باید **همان** شناسه‌ی قبلی حفظ شود؛
    /// وگرنه کلید idempotency در سمت مصرف‌کننده عوض می‌شود و پیام تکراری، تکراری تشخیص داده نمی‌شود.
    /// (این باگ واقعی در همین مرحله با تست گرفته شد.)
    /// </summary>
    protected IntegrationEvent(Guid eventId, DateTimeOffset occurredOn)
    {
        EventId = eventId;
        OccurredOn = occurredOn;
    }

    public Guid EventId { get; }

    public DateTimeOffset OccurredOn { get; }

    public string EventName => GetType().Name;
}
