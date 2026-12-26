using AftabShop.Application.Abstractions;
using AftabShop.Application.IntegrationEvents;
using AftabShop.Domain.Ordering;
using AftabShop.Domain.Ordering.Services;
using AftabShop.Infrastructure.Outbox;
using AftabShop.Infrastructure.Persistence;
using AftabShop.Infrastructure.Persistence.Repositories;
using AftabShop.Infrastructure.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace AftabShop.Infrastructure.Tests;

/// <summary>
/// تست‌های الگوی Outbox: اتمیک‌بودن، انتشار قابل‌اعتماد، تلاش مجدد و idempotency.
/// این‌ها همان تست‌هایی هستند که تفاوت «دمو» و «سیستم قابل‌اعتماد» را می‌سازند.
/// </summary>
public class OutboxTests
{
    private sealed class RecordingIntegrationEventBus : IIntegrationEventBus
    {
        public List<IIntegrationEvent> Published { get; } = [];

        public bool ShouldFail { get; set; }

        public Task PublishAsync(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
        {
            if (ShouldFail)
                throw new InvalidOperationException("بروکر در دسترس نیست.");

            Published.Add(integrationEvent);
            return Task.CompletedTask;
        }
    }

    private static readonly OrderPlacedIntegrationEvent SampleEvent = new(
        Guid.NewGuid(),
        Guid.NewGuid(),
        810_000m,
        "IRR",
        [new OrderItemPayload(Guid.NewGuid(), 2)],
        InfrastructureTestData.Now);

    private static ServiceProvider BuildProvider(SqliteTestContext database, IIntegrationEventBus bus)
    {
        var services = new ServiceCollection();
        services.AddDbContext<AftabShopDbContext>(options => options.UseSqlite(database.Connection));
        services.AddSingleton<IIntegrationEventBus>(bus);
        services.AddSingleton(TimeProvider.System);
        services.AddLogging();

        return services.BuildServiceProvider();
    }

    private static OutboxProcessor CreateProcessor(ServiceProvider provider)
        => new(
            provider.GetRequiredService<IServiceScopeFactory>(),
            TimeProvider.System,
            NullLogger<OutboxProcessor>.Instance);

    [Fact]
    public async Task پیام_Outbox_در_همان_تراکنش_ذخیره_می‌شود()
    {
        using var database = new SqliteTestContext();

        await using (var context = database.NewContext())
        {
            await new EfOutbox(context).EnqueueAsync(SampleEvent);
            await context.SaveChangesAsync();
        }

        await using var readContext = database.NewContext();
        var message = await readContext.OutboxMessages.SingleAsync();

        Assert.Equal(SampleEvent.EventId, message.Id);
        Assert.Equal(typeof(OrderPlacedIntegrationEvent).FullName, message.Type);
        Assert.Null(message.ProcessedOn);
        Assert.Contains("IRR", message.Payload);
    }

    [Fact]
    public async Task پردازشگر_پیام_را_منتشر_و_علامت_گذاری_می‌کند()
    {
        using var database = new SqliteTestContext();
        var bus = new RecordingIntegrationEventBus();

        await using (var context = database.NewContext())
        {
            await new EfOutbox(context).EnqueueAsync(SampleEvent);
            await context.SaveChangesAsync();
        }

        await using var provider = BuildProvider(database, bus);
        var processed = await CreateProcessor(provider).ProcessPendingAsync();

        Assert.Equal(1, processed);
        Assert.Single(bus.Published);
        Assert.Equal(SampleEvent.EventId, bus.Published[0].EventId);

        await using var readContext = database.NewContext();
        var message = await readContext.OutboxMessages.SingleAsync();
        Assert.NotNull(message.ProcessedOn);
        Assert.Equal(0, message.Attempts);
    }

    [Fact]
    public async Task شکست_انتشار_باعث_تلاش_مجدد_و_ثبت_خطا_می‌شود()
    {
        using var database = new SqliteTestContext();
        var bus = new RecordingIntegrationEventBus { ShouldFail = true };

        await using (var context = database.NewContext())
        {
            await new EfOutbox(context).EnqueueAsync(SampleEvent);
            await context.SaveChangesAsync();
        }

        await using var provider = BuildProvider(database, bus);
        var processor = CreateProcessor(provider);

        var processed = await processor.ProcessPendingAsync();

        Assert.Equal(0, processed);

        await using (var checkContext = database.NewContext())
        {
            var failed = await checkContext.OutboxMessages.SingleAsync();
            Assert.Equal(1, failed.Attempts);
            Assert.Null(failed.ProcessedOn);
            Assert.Contains("بروکر", failed.Error);
        }

        // بروکر برمی‌گردد؛ تلاش بعدی موفق می‌شود
        bus.ShouldFail = false;
        Assert.Equal(1, await processor.ProcessPendingAsync());

        await using var finalContext = database.NewContext();
        var message = await finalContext.OutboxMessages.SingleAsync();
        Assert.NotNull(message.ProcessedOn);
        Assert.Equal(1, message.Attempts);
    }

    [Fact]
    public async Task رویداد_پردازش‌شده_دوباره_منتشر_نمی‌شود()
    {
        using var database = new SqliteTestContext();
        var bus = new RecordingIntegrationEventBus();

        await using (var context = database.NewContext())
        {
            await new EfOutbox(context).EnqueueAsync(SampleEvent);
            await context.SaveChangesAsync();
        }

        await using var provider = BuildProvider(database, bus);
        var processor = CreateProcessor(provider);

        await processor.ProcessPendingAsync();
        var secondRun = await processor.ProcessPendingAsync();

        Assert.Equal(0, secondRun);
        Assert.Single(bus.Published);
    }

    [Fact]
    public async Task اگر_هندلر_رویداد_دامنه_شکست_بخورد_کل_تراکنش_برمی_گردد()
    {
        using var database = new SqliteTestContext();
        var failingPublisher = new FailingDomainEventPublisher();

        await using (var context = database.NewContext())
        {
            var order = InfrastructureTestData.NewOrder();
            await new EfOrderRepository(context).AddAsync(order);

            var unitOfWork = InfrastructureTestData.NewUnitOfWork(context, failingPublisher);

            await Assert.ThrowsAsync<InvalidOperationException>(() => unitOfWork.SaveChangesAsync());
        }

        // مهم‌ترین assert: هیچ سفارشی ذخیره نشده است (اتمیک‌بودن تراکنش)
        await using var readContext = database.NewContext();
        Assert.Empty(await readContext.Orders.ToListAsync());
    }

    private sealed class FailingDomainEventPublisher : IDomainEventPublisher
    {
        public Task PublishAsync(IReadOnlyCollection<AftabShop.SharedKernel.BuildingBlocks.IDomainEvent> domainEvents, CancellationToken cancellationToken = default)
            => throw new InvalidOperationException("هندلر رویداد شکست خورد.");
    }
}
