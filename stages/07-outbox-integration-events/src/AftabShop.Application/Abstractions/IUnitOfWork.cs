namespace AftabShop.Application.Abstractions;

/// <summary>
/// پورت «واحد کار» (Unit of Work): مرز تراکنش و نقطه‌ی Commit.
/// چرا در لایه‌ی اپلیکیشن و نه دامنه؟ چون دامنه تراکنش نمی‌شناسد؛ تراکنش یک موضوع فنی است.
/// نکته‌ی مهم برای مرحله ۰۴: پیاده‌سازی این متد باید «رویدادهای دامنه‌ی Aggregateها را پس از
/// موفقیت تراکنش منتشر کند» — همین‌جا است که Outbox معنادار می‌شود.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
