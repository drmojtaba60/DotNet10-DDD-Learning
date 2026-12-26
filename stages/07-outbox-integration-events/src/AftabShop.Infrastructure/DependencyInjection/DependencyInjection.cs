using AftabShop.Application.Abstractions;
using AftabShop.Domain.Ordering;
using AftabShop.Domain.Ordering.Services;
using AftabShop.Infrastructure.Events;
using AftabShop.Infrastructure.Outbox;
using AftabShop.Infrastructure.Persistence;
using AftabShop.Infrastructure.Persistence.ReadModels;
using AftabShop.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AftabShop.Infrastructure.DependencyInjection;

/// <summary>
/// «ریشه‌ی ترکیب» (Composition Root) زیرساخت.
/// این تنها جایی است که می‌دانیم پیاده‌سازی‌ها EF Core هستند؛ لایه‌های بالاتر فقط پورت‌ها را می‌بینند.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AftabShopDbContext>(options => options.UseSqlite(connectionString));

        services.AddScoped<IOrderRepository, EfOrderRepository>();
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();
        services.AddScoped<IOrderNumberGenerator, EfOrderNumberGenerator>();
        services.AddScoped<IProductPriceProvider, EfProductPriceProvider>();
        services.AddScoped<AftabShop.Application.Ordering.ReadModels.IOrderReadModel, EfOrderReadModel>();

        // انتشار رویداد درون‌پروسه‌ای.
        // نکته‌ی مهم (باگ واقعی همین مرحله): این کلاس هندلرها را از DI می‌گیرد و هندلرها Scoped هستند،
        // پس خودش هم باید Scoped باشد. Singleton بودن آن باعث خطای
        // «Cannot resolve scoped service ... from root provider» می‌شود.
        services.AddScoped<IDomainEventPublisher, InProcessDomainEventPublisher>();

        // Outbox (مرحله ۰۷): ثبت اتمیک رویداد + انتشار قابل‌اعتماد با پردازشگر پس‌زمینه
        services.AddScoped<IOutbox, EfOutbox>();
        services.AddScoped<IIntegrationEventBus, InProcessIntegrationEventBus>();
        services.AddHostedService<OutboxProcessor>();

        // .NET 8+ : TimeProvider جای DateTime.Now را می‌گیرد و تست‌پذیری می‌دهد.
        services.TryAddTimeProvider();

        return services;
    }

    private static void TryAddTimeProvider(this IServiceCollection services)
    {
        if (services.All(descriptor => descriptor.ServiceType != typeof(TimeProvider)))
            services.AddSingleton(TimeProvider.System);
    }
}
