using AftabShop.SharedKernel.BuildingBlocks;

namespace AftabShop.Application.Abstractions;

/// <summary>
/// پورت انتشار رویدادهای دامنه.
/// در مرحله ۰۴ پیاده‌سازی «درون‌پروسه‌ای» است (فراخوانی مستقیم هندلرها پس از Commit).
/// در مرحله ۰۷ همین پورت با یک پیاده‌سازی Outbox جایگزین می‌شود تا انتشار «قابل اعتماد» شود.
/// نکته‌ی طراحی: مصرف‌کننده‌ی رویداد (Application) چیزی از مکانیزم انتشار نمی‌داند.
/// </summary>
public interface IDomainEventPublisher
{
    Task PublishAsync(IReadOnlyCollection<IDomainEvent> domainEvents, CancellationToken cancellationToken = default);
}

/// <summary>
/// قرارداد هندلر یک رویداد دامنه‌ی مشخص.
/// توجه کنید که این «رویداد دامنه» است، نه رویداد یکپارچه‌سازی؛ هندلر آن در همان تراکنش/پروسه اجرا می‌شود.
/// </summary>
public interface IDomainEventHandler<in TDomainEvent> where TDomainEvent : IDomainEvent
{
    Task HandleAsync(TDomainEvent domainEvent, CancellationToken cancellationToken = default);
}
