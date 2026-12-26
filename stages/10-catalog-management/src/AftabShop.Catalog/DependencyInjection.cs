using AftabShop.Application.Abstractions;
using AftabShop.Application.Cqrs;
using AftabShop.Application.IntegrationEvents;
using AftabShop.Catalog.Application;
using AftabShop.Catalog.Contracts;
using AftabShop.Catalog.Domain;
using AftabShop.Catalog.Persistence;
using AftabShop.Catalog.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AftabShop.Catalog;

/// <summary>
/// ثبت ماژول کاتالوگ. تنها چیزی که از بیرون دیده می‌شود: این متد + <see cref="ICatalogApi"/>.
/// مرحله ۱۰: هندلرها و اعتبارسنج‌های «مدیریت محصولات» هم مثل ماژول سفارش با
/// اسکن اسمبلی ثبت می‌شوند — نه با AddScoped دستی که روزی فراموش می‌شود.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddCatalog(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<CatalogDbContext>(options => options.UseSqlite(connectionString));

        // قرارداد عمومی + پورت‌های داخلی ماژول
        services.AddScoped<ICatalogApi, CatalogApi>();
        services.AddScoped<IProductRepository, EfProductRepository>();
        services.AddScoped<ICatalogUnitOfWork, EfCatalogUnitOfWork>();

        // مصرف‌کننده‌ی رویداد سفارش (idempotent) — از مرحله ۰۸
        services.AddScoped<IIntegrationEventHandler<OrderPlacedIntegrationEvent>, OrderPlacedStockReservationHandler>();

        // Command/Query Handlerها و اعتبارسنج‌ها: اسکن اسمبلی کاتالوگ
        var catalogAssembly = typeof(DependencyInjection).Assembly;

        foreach (var type in catalogAssembly.GetTypes().Where(IsConcrete))
        {
            foreach (var serviceType in type.GetInterfaces().Where(IsModuleService))
                services.AddScoped(serviceType, type);
        }

        return services;
    }

    private static bool IsConcrete(Type type)
        => type is { IsClass: true, IsAbstract: false } && !type.IsGenericTypeDefinition;

    /// <summary>
    /// فقط قراردادهای خط لوله ثبت می‌شوند (هندلر/اعتبارسنج).
    /// توجه: <c>IIntegrationEventHandler&lt;&gt;</c> را این‌جا ثبت نمی‌کنیم چون با AddScoped صریح بالا
    /// از قبل ثبت شده است؛ ثبت دوباره باعث می‌شود یک مصرف‌کننده دو بار اجرا شود.
    /// </summary>
    private static bool IsModuleService(Type interfaceType)
        => interfaceType.IsGenericType
           && interfaceType.GetGenericTypeDefinition() is var open
           && (open == typeof(IRequestHandler<,>)
               || open == typeof(IRequestValidator<>));
}
