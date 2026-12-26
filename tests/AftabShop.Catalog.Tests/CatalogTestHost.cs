using AftabShop.Application.Abstractions;
using AftabShop.Application.Cqrs;
using AftabShop.Catalog.Contracts;
using AftabShop.Catalog.Domain;
using AftabShop.Catalog.Persistence;
using AftabShop.Catalog.Persistence.Repositories;
using AftabShop.SharedKernel.BuildingBlocks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AftabShop.Catalog.Tests;

/// <summary>ساعت ثابت: تست‌ها باید تکرارپذیر باشند، نه وابسته به ساعت سیستم.</summary>
internal sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}

/// <summary>ثبت رویدادهای منتشرشده تا بتوانیم درباره‌ی انتشار هم Assert بنویسیم.</summary>
internal sealed class RecordingDomainEventPublisher : IDomainEventPublisher
{
    public List<IDomainEvent> Published { get; } = [];

    public Task PublishAsync(IReadOnlyCollection<IDomainEvent> domainEvents, CancellationToken cancellationToken = default)
    {
        Published.AddRange(domainEvents);
        return Task.CompletedTask;
    }
}

/// <summary>
/// بستر تست «سناریوهای مدیریت محصول».
///
/// چرا DI واقعی و نه ساخت دستی هندلرها؟ چون هدف این تست‌ها بررسی زنجیره‌ی کامل است:
/// API کاتالوگ → Sender → Behavior اعتبارسنجی → هندلر → مخزن → واحد کار.
/// اگر هندلری در DI جا بیفتد، همین‌جا لو می‌رود (در تست واحدِ هندلر لو نمی‌رفت).
/// </summary>
internal sealed class CatalogTestHost : IDisposable
{
    public static readonly DateTimeOffset Now = new(2026, 12, 26, 10, 0, 0, TimeSpan.Zero);

    private readonly CatalogTestContext _database = new();
    private readonly ServiceProvider _provider;
    private readonly IServiceScope _scope;

    public CatalogTestHost(DateTimeOffset? now = null)
    {
        Database = _database.NewContext();

        var services = new ServiceCollection();
        services.AddLogging(builder => builder.SetMinimumLevel(LogLevel.Warning));
        services.AddSingleton(Database);
        services.AddSingleton<IDomainEventPublisher>(Publisher);
        services.AddSingleton<TimeProvider>(new FixedTimeProvider(now ?? Now));

        services.AddScoped<IProductRepository, EfProductRepository>();
        services.AddScoped<ICatalogUnitOfWork, EfCatalogUnitOfWork>();
        services.AddScoped<ICatalogApi, CatalogApi>();
        services.AddScoped<ISender, Sender>();
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        // همان اسکنی که DependencyInjection.AddCatalog انجام می‌دهد
        foreach (var type in typeof(ICatalogUnitOfWork).Assembly.GetTypes()
                     .Where(type => type is { IsClass: true, IsAbstract: false } && !type.IsGenericTypeDefinition))
        {
            foreach (var serviceType in type.GetInterfaces().Where(IsPipelineContract))
                services.AddScoped(serviceType, type);
        }

        _provider = services.BuildServiceProvider();
        _scope = _provider.CreateScope();
    }

    public CatalogDbContext Database { get; }

    public RecordingDomainEventPublisher Publisher { get; } = new();

    public ICatalogApi Api => _scope.ServiceProvider.GetRequiredService<ICatalogApi>();

    public ISender Sender => _scope.ServiceProvider.GetRequiredService<ISender>();

    /// <summary>ثبت سریع یک کالا و برگرداندن شناسه‌اش (برای تست‌هایی که به کالای موجود نیاز دارند).</summary>
    public async Task<Guid> SeedProductAsync(
        string sku = "ABK-7001",
        string title = "کتاب تست",
        decimal price = 150_000m,
        int stock = 10)
    {
        var result = await Api.RegisterAsync(new RegisterProductInput(sku, title, price, "IRR", stock));
        Assert.True(result.IsSuccess, $"ثبت کالا در بستر تست شکست خورد: {result.Error.Code}");

        return result.Value;
    }

    private static bool IsPipelineContract(Type interfaceType)
        => interfaceType.IsGenericType
           && interfaceType.GetGenericTypeDefinition() is var open
           && (open == typeof(IRequestHandler<,>) || open == typeof(IRequestValidator<>));

    public void Dispose()
    {
        _scope.Dispose();
        _provider.Dispose();
        Database.Dispose();
        _database.Dispose();
    }
}

/// <summary>
/// Sender برای تست‌های سطح «قرارداد» (که فقط می‌خوانند).
/// در تست‌های نوشتن از <see cref="CatalogTestHost"/> استفاده می‌کنیم.
/// </summary>
internal static class TestSenderFactory
{
    public static ISender Create(CatalogDbContext dbContext)
    {
        var services = new ServiceCollection();
        services.AddLogging(builder => builder.SetMinimumLevel(LogLevel.Warning));
        services.AddSingleton(dbContext);
        services.AddSingleton<TimeProvider>(new FixedTimeProvider(CatalogTestHost.Now));
        services.AddSingleton<IDomainEventPublisher>(new RecordingDomainEventPublisher());
        services.AddScoped<IProductRepository, EfProductRepository>();
        services.AddScoped<ICatalogUnitOfWork, EfCatalogUnitOfWork>();
        services.AddScoped<ISender, Sender>();
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        foreach (var type in typeof(ICatalogUnitOfWork).Assembly.GetTypes()
                     .Where(type => type is { IsClass: true, IsAbstract: false } && !type.IsGenericTypeDefinition))
        {
            foreach (var serviceType in type.GetInterfaces().Where(IsPipelineContract))
                services.AddScoped(serviceType, type);
        }

        return services.BuildServiceProvider().GetRequiredService<ISender>();

        static bool IsPipelineContract(Type interfaceType)
            => interfaceType.IsGenericType
               && interfaceType.GetGenericTypeDefinition() is var open
               && (open == typeof(IRequestHandler<,>) || open == typeof(IRequestValidator<>));
    }
}
