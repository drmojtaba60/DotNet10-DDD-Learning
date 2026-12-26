using AftabShop.Infrastructure.Persistence.ReadModels;
using AftabShop.Infrastructure.Persistence.Repositories;
using AftabShop.Infrastructure.Tests.Infrastructure;

namespace AftabShop.Infrastructure.Tests;

/// <summary>
/// تست‌های Read Model. ارزش این تست‌ها در گرفتن خطاهای «ترجمه به SQL» است:
/// پروجکشن‌های پیچیده (اشیاء ارزشی، انواع تحت مالکیت، زیرمجموعه‌ها) ممکن است در حافظه کار کنند
/// و در SQL نشکنند؛ فقط اجرای واقعی روی دیتابیس این را ثابت می‌کند.
/// </summary>
public class ReadModelTests
{
    private static async Task<(Guid OrderId, Guid CustomerId)> SeedOrderAsync(SqliteTestContext database)
    {
        var order = InfrastructureTestData.NewOrder();

        await using var context = database.NewContext();
        await new EfOrderRepository(context).AddAsync(order);
        await InfrastructureTestData.NewUnitOfWork(context, new RecordingDomainEventPublisher()).SaveChangesAsync();

        return (order.Id.Value, order.CustomerId.Value);
    }

    [Fact]
    public async Task نمای_جزئیات_سفارش_با_اقلام_و_آدرس_برمی_گردد()
    {
        using var database = new SqliteTestContext();
        var (orderId, _) = await SeedOrderAsync(database);

        await using var context = database.NewContext();
        var view = await new EfOrderReadModel(context).FindAsync(orderId);

        Assert.NotNull(view);
        Assert.Equal("ORD-20261226-0001", view.Number);
        Assert.Equal("Draft", view.Status);
        Assert.Equal(900_000m, view.Total);
        Assert.Equal(90_000m, view.Discount);
        Assert.Equal(810_000m, view.PayableTotal);
        Assert.Equal(2, view.TotalItems);
        Assert.Equal("تهران", view.ShippingAddress!.City);

        var line = Assert.Single(view.Lines);
        Assert.Equal("ABK-1024", line.Sku);
        Assert.Equal(900_000m, line.LineTotal);
    }

    [Fact]
    public async Task نمای_خلاصه_برای_فهرست_مشتری_درست_است()
    {
        using var database = new SqliteTestContext();
        var (_, customerId) = await SeedOrderAsync(database);

        await using var context = database.NewContext();
        var summaries = await new EfOrderReadModel(context).ListByCustomerAsync(customerId);

        var summary = Assert.Single(summaries);
        Assert.Equal("ORD-20261226-0001", summary.Number);
        Assert.Equal(810_000m, summary.PayableTotal);
        Assert.Equal(2, summary.TotalItems);
    }

    [Fact]
    public async Task نمای_آخرین_سفارش‌ها_محدودیت_تعداد_را_رعایت_می‌کند()
    {
        using var database = new SqliteTestContext();

        await using (var writeContext = database.NewContext())
        {
            var repository = new EfOrderRepository(writeContext);
            await repository.AddAsync(InfrastructureTestData.NewOrder("ORD-20261226-0001"));
            await repository.AddAsync(InfrastructureTestData.NewOrder("ORD-20261226-0002"));
            await InfrastructureTestData.NewUnitOfWork(writeContext, new RecordingDomainEventPublisher()).SaveChangesAsync();
        }

        await using var readContext = database.NewContext();
        var recent = await new EfOrderReadModel(readContext).ListRecentAsync(1);

        Assert.Single(recent);
    }
}
