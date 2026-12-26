using AftabShop.Application.Abstractions;
using AftabShop.SharedKernel.BuildingBlocks;
using AftabShop.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace AftabShop.Infrastructure.Tests.Infrastructure;

/// <summary>
/// بستر تست: یک دیتابیس SQLite درون‌حافظه‌ای با اتصال باز (تا با بسته‌شدن اتصال پاک نشود).
/// چرا SQLite و نه یک Mock؟ چون ارزشمندترین تست‌های زیرساخت، «تست نگاشت» هستند:
/// اگر نگاشت اشیاء ارزشی، نوع تحت مالکیت یا مبدل شناسه غلط باشد، فقط با یک دیتابیس واقعی پیدا می‌شود.
/// </summary>
internal sealed class SqliteTestContext : IDisposable
{
    private readonly SqliteConnection _connection;

    public SqliteTestContext()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        using var context = NewContext();
        context.Database.EnsureCreated();
    }

    /// <summary>اتصال باز به دیتابیس درون‌حافظه‌ای؛ برای ساخت ServiceProvider تست لازم است.</summary>
    public SqliteConnection Connection => _connection;

    public AftabShopDbContext NewContext()
        => new(new DbContextOptionsBuilder<AftabShopDbContext>()
            .UseSqlite(_connection)
            .EnableSensitiveDataLogging()
            .Options);

    public void Dispose() => _connection.Dispose();
}

/// <summary>انتشاردهنده‌ی جعلی برای بررسی رویدادهای منتشرشده در Unit of Work.</summary>
internal sealed class RecordingDomainEventPublisher : IDomainEventPublisher
{
    public List<IDomainEvent> Published { get; } = [];

    public Task PublishAsync(IReadOnlyCollection<IDomainEvent> domainEvents, CancellationToken cancellationToken = default)
    {
        Published.AddRange(domainEvents);
        return Task.CompletedTask;
    }
}

internal static class InfrastructureTestData
{
    internal static readonly DateTimeOffset Now = new(2026, 12, 26, 10, 0, 0, TimeSpan.Zero);

    internal static AftabShop.Infrastructure.Persistence.EfUnitOfWork NewUnitOfWork(
        AftabShopDbContext context,
        IDomainEventPublisher publisher)
        => new(context, publisher, NullLogger<AftabShop.Infrastructure.Persistence.EfUnitOfWork>.Instance);

    internal static AftabShop.Domain.Ordering.Order NewOrder(string number = "ORD-20261226-0001")
    {
        var order = AftabShop.Domain.Ordering.Order.Create(
            AftabShop.Domain.Ordering.ValueObjects.CustomerId.New(),
            AftabShop.Domain.Ordering.ValueObjects.Currency.IRR,
            AftabShop.Domain.Ordering.ValueObjects.OrderNumber.Create(number),
            Now);

        order.AddLine(
            AftabShop.Domain.Ordering.ValueObjects.ProductRef.Create(
                Guid.Parse("11111111-1111-1111-1111-111111111111"), "ABK-1024", "طراحی دامنه‌محور"),
            AftabShop.Domain.Ordering.ValueObjects.Money.Create(450_000m, AftabShop.Domain.Ordering.ValueObjects.Currency.IRR),
            AftabShop.Domain.Ordering.ValueObjects.Quantity.Create(2),
            Now);

        order.SetShippingAddress(AftabShop.Domain.Ordering.ValueObjects.Address.Create(
            "تهران", "تهران", "خیابان ولیعصر، پلاک ۱۲", "1234567890", "سمیرا رضایی", "09121234567"));

        order.ApplyDiscount(
            AftabShop.Domain.Ordering.ValueObjects.Money.Create(90_000m, AftabShop.Domain.Ordering.ValueObjects.Currency.IRR),
            Now);

        return order;
    }
}
