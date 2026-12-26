namespace AftabShop.Catalog.Domain;

/// <summary>
/// «واحد کار» این Bounded Context — عمداً جدا از <c>IUnitOfWork</c> سفارش.
/// چرا؟ چون هر ماژول مالک DbContext خودش است؛ یک اینترفیس مشترک باعث می‌شد
/// یک پیاده‌سازی، دو دیتابیس را کنترل کند و مرز فیزیکی مرحله ۰۸ بی‌معنا شود.
/// </summary>
public interface ICatalogUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
