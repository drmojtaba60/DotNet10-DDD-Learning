using AftabShop.Catalog.Domain;
using AftabShop.Catalog.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace AftabShop.Catalog.Persistence;

/// <summary>
/// DbContext اختصاصی ماژول کاتالوگ.
/// چرا DbContext جدا و پایگاه‌داده‌ی جدا؟
/// تا «مرز» فقط یک قرارداد اجتماعی نباشد: کاتالوگ نمی‌تواند با یک JOIN ساده، داده‌ی سفارش را بخواند.
/// در مونولیت ماژولار می‌توان همان دیتابیس فیزیکی را با Schema جدا به کار برد؛ این‌جا یک فایل SQLite جدا
/// انتخاب شده تا مرز، کاملاً محسوس باشد.
/// </summary>
public sealed class CatalogDbContext(DbContextOptions<CatalogDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    public DbSet<ProcessedIntegrationEvent> ProcessedIntegrationEvents => Set<ProcessedIntegrationEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CatalogDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
