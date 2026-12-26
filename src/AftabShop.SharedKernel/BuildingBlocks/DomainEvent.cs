namespace AftabShop.SharedKernel.BuildingBlocks;

/// <summary>
/// پیاده‌سازی پایه‌ی رویداد دامنه به شکل record؛ چون رویداد یک «واقعیت گذشتۀ تغییرناپذیر» است،
/// record انتخاب طبیعی است (برابری مقداری + تغییرناپذیری).
/// </summary>
public abstract record DomainEvent : IDomainEvent
{
    protected DomainEvent(DateTimeOffset occurredOn)
    {
        EventId = Guid.CreateVersion7(); // Guid نسخه ۷: مرتب بر اساس زمان، دوستدار ایندکس دیتابیس
        OccurredOn = occurredOn;
    }

    public Guid EventId { get; }

    public DateTimeOffset OccurredOn { get; }

    /// <summary>نام رویداد از روی نام کلاس استخراج می‌شود تا نگهداری دستی لازم نباشد.</summary>
    public string EventName => GetType().Name;
}
