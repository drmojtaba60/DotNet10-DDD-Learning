using AftabShop.Application.IntegrationEvents;
using AftabShop.Catalog.Application;
using AftabShop.Catalog.Contracts;
using AftabShop.Catalog.Domain;
using AftabShop.Catalog.Persistence;
using AftabShop.Domain.Ordering.ValueObjects;
using AftabShop.Integration;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace AftabShop.Catalog.Tests;

/// <summary>بستر تست کاتالوگ: SQLite درون‌حافظه‌ای با اتصال باز.</summary>
internal sealed class CatalogTestContext : IDisposable
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public CatalogTestContext()
    {
        _connection.Open();
        using var context = NewContext();
        context.Database.EnsureCreated();
    }

    public CatalogDbContext NewContext()
        => new(new DbContextOptionsBuilder<CatalogDbContext>().UseSqlite(_connection).Options);

    public void Dispose() => _connection.Dispose();
}

public class CatalogPersistenceTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 26, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task مصرف_کننده_رویداد_موجودی_را_رزرو_می_کند()
    {
        using var database = new CatalogTestContext();
        var productId = Guid.NewGuid();

        await using (var seedContext = database.NewContext())
        {
            seedContext.Products.Add(Product.Register("ABK-9001", "کتاب تست", CatalogPrice.Create(100_000m, "IRR"), 10, Now));
            await seedContext.SaveChangesAsync();
            productId = seedContext.Products.Local.First().Id.Value;
        }

        var integrationEvent = new OrderPlacedIntegrationEvent(
            Guid.NewGuid(), Guid.NewGuid(), 200_000m, "IRR", [new OrderItemPayload(productId, 3)], Now);

        await using var context = database.NewContext();
        var handler = new OrderPlacedStockReservationHandler(context, TimeProvider.System, NullLogger<OrderPlacedStockReservationHandler>.Instance);

        await handler.HandleAsync(integrationEvent);

        var product = await context.Products.SingleAsync(p => p.Id == ProductId.From(productId));
        Assert.Equal(7, product.AvailableStock);
    }

    [Fact]
    public async Task مصرف_کننده_idempotent_است_و_تکرار_موجودی_را_دوباره_کم_نمی_کند()
    {
        using var database = new CatalogTestContext();
        Guid productId;

        await using (var seedContext = database.NewContext())
        {
            var product = Product.Register("ABK-9002", "کتاب تست ۲", CatalogPrice.Create(100_000m, "IRR"), 10, Now);
            seedContext.Products.Add(product);
            await seedContext.SaveChangesAsync();
            productId = product.Id.Value;
        }

        var integrationEvent = new OrderPlacedIntegrationEvent(
            Guid.NewGuid(), Guid.NewGuid(), 200_000m, "IRR", [new OrderItemPayload(productId, 2)], Now);

        await using (var firstContext = database.NewContext())
            await new OrderPlacedStockReservationHandler(firstContext, TimeProvider.System, NullLogger<OrderPlacedStockReservationHandler>.Instance)
                .HandleAsync(integrationEvent);

        await using (var secondContext = database.NewContext())
            await new OrderPlacedStockReservationHandler(secondContext, TimeProvider.System, NullLogger<OrderPlacedStockReservationHandler>.Instance)
                .HandleAsync(integrationEvent);   // همان شناسه‌ی رویداد ⇒ باید نادیده گرفته شود

        await using var readContext = database.NewContext();
        var stored = await readContext.Products.SingleAsync(p => p.Id == ProductId.From(productId));
        Assert.Equal(8, stored.AvailableStock);
        Assert.Single(await readContext.ProcessedIntegrationEvents.ToListAsync());
    }

    [Fact]
    public async Task کمبود_موجودی_باعث_شکست_مصرف_کننده_نمی_شود()
    {
        using var database = new CatalogTestContext();
        Guid productId;

        await using (var seedContext = database.NewContext())
        {
            var product = Product.Register("ABK-9003", "کتاب کمیاب", CatalogPrice.Create(100_000m, "IRR"), 1, Now);
            seedContext.Products.Add(product);
            await seedContext.SaveChangesAsync();
            productId = product.Id.Value;
        }

        var integrationEvent = new OrderPlacedIntegrationEvent(
            Guid.NewGuid(), Guid.NewGuid(), 500_000m, "IRR", [new OrderItemPayload(productId, 5)], Now);

        await using var context = database.NewContext();
        await new OrderPlacedStockReservationHandler(context, TimeProvider.System, NullLogger<OrderPlacedStockReservationHandler>.Instance)
            .HandleAsync(integrationEvent);

        var stored = await context.Products.SingleAsync(p => p.Id == ProductId.From(productId));
        Assert.Equal(1, stored.AvailableStock);           // موجودی دست‌نخورده
        Assert.Single(await context.ProcessedIntegrationEvents.ToListAsync()); // ولی رویداد پردازش‌شده ثبت شد
    }

    [Fact]
    public async Task قرارداد_عمومی_کاتالوگ_قیمت_و_موجودی_می_دهد()
    {
        using var database = new CatalogTestContext();

        await using (var seedContext = database.NewContext())
        {
            seedContext.Products.Add(Product.Register("ABK-9004", "کتاب قرارداد", CatalogPrice.Create(250_000m, "IRR"), 4, Now));
            await seedContext.SaveChangesAsync();
        }

        await using var context = database.NewContext();
        var api = new CatalogApi(context, TestSenderFactory.Create(context));

        var products = await api.ListAsync();
        var summary = Assert.Single(products);
        Assert.Equal(250_000m, summary.PriceAmount);
        Assert.Equal(4, summary.AvailableStock);

        var price = await api.GetPriceAsync(summary.ProductId, "IRR");
        Assert.NotNull(price);
        Assert.Equal("ABK-9004", price.Sku);

        Assert.Null(await api.GetPriceAsync(summary.ProductId, "USD"));   // واحد پول ناهمسان
    }

    [Fact]
    public async Task لایه_ی_مبدل_قرارداد_کاتالوگ_را_به_مدل_سفارش_ترجمه_می_کند()
    {
        using var database = new CatalogTestContext();

        await using (var seedContext = database.NewContext())
        {
            seedContext.Products.Add(Product.Register("ABK-9005", "کتاب مبدل", CatalogPrice.Create(320_000m, "IRR"), 9, Now));
            await seedContext.SaveChangesAsync();
        }

        await using var context = database.NewContext();
        var catalogApi = new CatalogApi(context, TestSenderFactory.Create(context));
        var products = await catalogApi.ListAsync();

        var provider = new CatalogProductPriceProvider(catalogApi);
        var productPrice = await provider.FindAsync(products[0].ProductId, Currency.IRR);

        Assert.NotNull(productPrice);
        Assert.Equal(320_000m, productPrice.UnitPrice.Amount);      // Money دامنه‌ی سفارش
        Assert.Equal("ABK-9005", productPrice.Sku.Value);           // Sku دامنه‌ی سفارش
        Assert.Equal(Currency.IRR, productPrice.UnitPrice.Currency);

        Assert.Null(await provider.FindAsync(products[0].ProductId, Currency.USD));
    }
}
