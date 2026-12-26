using AftabShop.Domain.Ordering;
using AftabShop.Domain.Ordering.Events;
using AftabShop.Domain.Ordering.Services;
using AftabShop.Domain.Ordering.ValueObjects;
using AftabShop.Infrastructure.Persistence;
using AftabShop.Infrastructure.Persistence.Repositories;
using AftabShop.Infrastructure.Persistence.Seed;
using AftabShop.Infrastructure.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace AftabShop.Infrastructure.Tests;

/// <summary>
/// تست‌های نگاشت EF Core. این‌ها همان تست‌هایی هستند که باگ‌های «نامرئی» را می‌گیرند:
/// اشیاء ارزشی، انواع تحت مالکیت، مبدل شناسه‌ها، ماشین حالت و رویدادها.
/// </summary>
public class PersistenceMappingTests
{
    [Fact]
    public async Task مهاجرت_ها_روی_پایگاه_داده_اعمال_می_شوند()
    {
        // این‌جا از EnsureCreated استفاده نمی‌کنیم؛ می‌خواهیم خودِ مهاجرت‌ها اجرا شوند.
        using var connection = new Microsoft.Data.Sqlite.SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();
        await using var context = new AftabShopDbContext(
            new Microsoft.EntityFrameworkCore.DbContextOptionsBuilder<AftabShopDbContext>()
                .UseSqlite(connection)
                .Options);

        // اگر کسی مدل را تغییر دهد و مهاجرت را فراموش کند، این تست در CI می‌شکند.
        await context.Database.MigrateAsync();

        var applied = await context.Database.GetAppliedMigrationsAsync();
        Assert.NotEmpty(applied);
    }
    [Fact]
    public async Task سفارش_با_همه‌ی_اشیاء_ارزشی_درست_ذخیره_و_بازخوانی_می‌شود()
    {
        using var database = new SqliteTestContext();
        var original = InfrastructureTestData.NewOrder();

        await using (var writeContext = database.NewContext())
        {
            var unitOfWork = InfrastructureTestData.NewUnitOfWork(writeContext, new RecordingDomainEventPublisher());
            await new EfOrderRepository(writeContext).AddAsync(original);
            await unitOfWork.SaveChangesAsync();
        }

        await using var readContext = database.NewContext();
        var loaded = await new EfOrderRepository(readContext).FindAsync(original.Id);

        Assert.NotNull(loaded);
        Assert.Equal(original.Number, loaded.Number);
        Assert.Equal(original.CustomerId, loaded.CustomerId);
        Assert.Equal(Currency.IRR, loaded.Currency);
        Assert.Equal(OrderStatus.Draft, loaded.Status);
        Assert.Equal(900_000m, loaded.Total.Amount);
        Assert.Equal(90_000m, loaded.Discount.Amount);
        Assert.Equal(810_000m, loaded.PayableTotal.Amount);
        Assert.Equal("تهران", loaded.ShippingAddress!.City);
        Assert.Equal("1234567890", loaded.ShippingAddress.PostalCode);

        var line = Assert.Single(loaded.Lines);
        Assert.Equal("ABK-1024", line.Product.Sku.Value);
        Assert.Equal(450_000m, line.UnitPrice.Amount);
        Assert.Equal(2, line.Quantity.Value);
        Assert.Equal(900_000m, line.LineTotal.Amount);
    }

    [Fact]
    public async Task تغییر_مقدار_قلم_در_دیتابیس_ذخیره_می‌شود()
    {
        using var database = new SqliteTestContext();
        var order = InfrastructureTestData.NewOrder();

        await using (var writeContext = database.NewContext())
        {
            await new EfOrderRepository(writeContext).AddAsync(order);
            await InfrastructureTestData.NewUnitOfWork(writeContext, new RecordingDomainEventPublisher()).SaveChangesAsync();
        }

        await using (var updateContext = database.NewContext())
        {
            var repository = new EfOrderRepository(updateContext);
            var loaded = await repository.FindAsync(order.Id);
            loaded!.ChangeLineQuantity(
                Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Quantity.Create(5),
                InfrastructureTestData.Now);

            await InfrastructureTestData.NewUnitOfWork(updateContext, new RecordingDomainEventPublisher()).SaveChangesAsync();
        }

        await using var readContext = database.NewContext();
        var reloaded = await new EfOrderRepository(readContext).FindAsync(order.Id);

        Assert.Equal(5, reloaded!.Lines.Single().Quantity.Value);
        Assert.Equal(2_250_000m, reloaded.Total.Amount);
    }

    [Fact]
    public async Task رویدادهای_دامنه_پس_از_ذخیره_انتشار_می‌یابند_و_پاک_می_شوند()
    {
        using var database = new SqliteTestContext();
        var order = InfrastructureTestData.NewOrder();
        var publisher = new RecordingDomainEventPublisher();

        await using var context = database.NewContext();
        await new EfOrderRepository(context).AddAsync(order);
        await InfrastructureTestData.NewUnitOfWork(context, publisher).SaveChangesAsync();

        Assert.Empty(order.DomainEvents); // پس از انتشار، دامنه پاک می‌شود
        Assert.Contains(publisher.Published, e => e is OrderCreatedDomainEvent);
        Assert.Contains(publisher.Published, e => e is OrderLineAddedDomainEvent);
        Assert.Contains(publisher.Published, e => e is OrderDiscountAppliedDomainEvent);
    }

    [Fact]
    public async Task شماره_سفارش_به‌صورت_روزانه_و_بدون_تکرار_تولید_می‌شود()
    {
        using var database = new SqliteTestContext();
        await using var context = database.NewContext();
        var generator = new EfOrderNumberGenerator(context);
        var today = new DateOnly(2026, 12, 26);

        var numbers = new List<string>();
        for (var i = 0; i < 3; i++)
            numbers.Add((await generator.NextAsync(today)).Value);

        Assert.Equal(["ORD-20261226-0001", "ORD-20261226-0002", "ORD-20261226-0003"], numbers);

        var tomorrow = await generator.NextAsync(new DateOnly(2026, 12, 27));
        Assert.Equal("ORD-20261227-0001", tomorrow.Value);
    }

    [Fact]
    public async Task فهرست_سفارش‌های_مشتری_و_بررسی_شماره_کار_می‌کند()
    {
        using var database = new SqliteTestContext();
        var order = InfrastructureTestData.NewOrder();

        await using (var writeContext = database.NewContext())
        {
            await new EfOrderRepository(writeContext).AddAsync(order);
            await InfrastructureTestData.NewUnitOfWork(writeContext, new RecordingDomainEventPublisher()).SaveChangesAsync();
        }

        await using var readContext = database.NewContext();
        var repository = new EfOrderRepository(readContext);

        var byCustomer = await repository.ListByCustomerAsync(order.CustomerId);
        Assert.Single(byCustomer);
        Assert.True(await repository.ExistsByNumberAsync(order.Number));
        Assert.False(await repository.ExistsByNumberAsync(OrderNumber.Create("ORD-20200101-9999")));
    }

    [Fact]
    public async Task قیمت_کالا_فقط_با_واحد_پول_همسان_برمی_گردد()
    {
        using var database = new SqliteTestContext();

        await using (var seedContext = database.NewContext())
            await DatabaseSeeder.SeedAsync(seedContext);

        await using var readContext = database.NewContext();
        var provider = new EfProductPriceProvider(readContext);

        var irr = await provider.FindAsync(DatabaseSeeder.BookDomainDrivenDesign, Currency.IRR);
        Assert.NotNull(irr);
        Assert.Equal(450_000m, irr.UnitPrice.Amount);

        var usdForIrrBook = await provider.FindAsync(DatabaseSeeder.BookDomainDrivenDesign, Currency.USD);
        Assert.Null(usdForIrrBook);

        var usd = await provider.FindAsync(DatabaseSeeder.BookPatterns, Currency.USD);
        Assert.Equal(55m, usd!.UnitPrice.Amount);
    }
}
