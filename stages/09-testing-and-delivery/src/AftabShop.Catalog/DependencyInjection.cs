using AftabShop.Application.Abstractions;
using AftabShop.Application.IntegrationEvents;
using AftabShop.Catalog.Application;
using AftabShop.Catalog.Contracts;
using AftabShop.Catalog.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AftabShop.Catalog;

/// <summary>
/// ثبت ماژول کاتالوگ. تنها چیزی که از بیرون دیده می‌شود: این متد + <see cref="ICatalogApi"/>.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddCatalog(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<CatalogDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<ICatalogApi, CatalogApi>();
        services.AddScoped<IIntegrationEventHandler<OrderPlacedIntegrationEvent>, OrderPlacedStockReservationHandler>();

        return services;
    }
}
