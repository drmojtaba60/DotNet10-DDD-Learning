using AftabShop.Domain.Ordering;
using AftabShop.Infrastructure.Outbox;
using AftabShop.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;

namespace AftabShop.Infrastructure.Persistence;

/// <summary>
/// DbContext = پیاده‌سازی ماندگاری برای Aggregateهای دامنه.
/// نکته‌های مهم:
/// ۱) این کلاس در Infrastructure است، نه در Domain؛ دامنه از وجود آن بی‌خبر است.
/// ۲) فقط Aggregate Root به‌عنوان DbSet عمومی است؛ <see cref="OrderLine"/> از مسیر سفارش مدیریت می‌شود.
/// ۳) پیکربندی نگاشت‌ها در کلاس‌های جدا (IEntityTypeConfiguration) است تا این فایل خوانا بماند.
/// </summary>
public sealed class AftabShopDbContext(DbContextOptions<AftabShopDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();

    public DbSet<ProductRecord> Products => Set<ProductRecord>();

    public DbSet<OrderNumberSequence> OrderNumberSequences => Set<OrderNumberSequence>();

    /// <summary>جدول Outbox (مرحله ۰۷).</summary>
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AftabShopDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
