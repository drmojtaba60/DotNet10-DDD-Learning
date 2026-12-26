namespace AftabShop.SharedKernel.BuildingBlocks;

/// <summary>
/// نشانگر «ریشه‌ی تجمیع» (Aggregate Root).
/// هر Aggregate یک مرز سازگاری (Consistency Boundary) است: تنها راه تغییردادن
/// محتوای درون آن، فراخوانی متدهای ریشه است. بیرون از Aggregate فقط با <see cref="AggregateRoot{TId}"/>
/// صحبت می‌کنیم و هرگز به موجودیت‌های داخلی، مستقیم دست نمی‌زنیم.
/// </summary>
public interface IAggregateRoot;

/// <summary>
/// پیاده‌سازی پایه‌ی Aggregate Root + نگهداری رویدادهای دامنه‌ی تولیدشده.
/// رویدادها «تا زمان Commit تراکنش» در حافظه نگه داشته می‌شوند و سپس
/// توسط لایه‌ی زیرساخت (Unit of Work) منتشر می‌شوند.
/// </summary>
public abstract class AggregateRoot<TId> : Entity<TId>, IAggregateRoot, IHasDomainEvents where TId : notnull
{
    private readonly List<IDomainEvent> _domainEvents = [];

    protected AggregateRoot(TId id) : base(id) { }

    /// <summary>رویدادهای دامنه‌ای که از آخرین Commit به بعد تولید شده‌اند (فقط خواندنی).</summary>
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>ثبت یک رویداد دامنه؛ متد محافظت‌شده است تا فقط رفتارهای خود Aggregate بتوانند رویداد تولید کنند.</summary>
    protected void Raise(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

    /// <summary>پاک‌سازی رویدادها؛ پس از انتشار موفق توسط Unit of Work صدا زده می‌شود.</summary>
    public void ClearDomainEvents() => _domainEvents.Clear();
}
