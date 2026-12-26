using System.Reflection;
using AftabShop.Api.Endpoints;
using AftabShop.Api.Http;
using AftabShop.Application.Abstractions;
using AftabShop.Application.Cqrs;
using AftabShop.Domain.Ordering.Policies;
using AftabShop.Application.Abstractions;
using AftabShop.Catalog;
using AftabShop.Catalog.Persistence;
using AftabShop.Infrastructure.DependencyInjection;
using AftabShop.Integration;
using AftabShop.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var orderingConnectionString = builder.Configuration.GetConnectionString("AftabShop") ?? "Data Source=aftabshop.db";
var catalogConnectionString = builder.Configuration.GetConnectionString("AftabCatalog") ?? "Data Source=aftabshop-catalog.db";

// ۱) زیرساخت: پورت‌ها به پیاده‌سازی‌های EF Core وصل می‌شوند
builder.Services.AddInfrastructure(orderingConnectionString);

// ۱-ب) ماژول کاتالوگ (Bounded Context دوم) — پایگاه‌داده و DbContext مستقل
builder.Services.AddCatalog(catalogConnectionString);

// ۱-ج) لایه‌ی مبدل: پورت «قیمت کالا» در سفارش، به قرارداد عمومی کاتالوگ ترجمه می‌شود.
//      این تنها جایی است که دو Bounded Context به هم می‌رسند.
builder.Services.AddScoped<IProductPriceProvider, CatalogProductPriceProvider>();

// ۲) CQRS: ثبت خودکار هندلرها و اعتبارسنج‌ها با اسکن اسمبلی لایه‌ی اپلیکیشن.
//    چرا اسکن؟ چون با رشد پروژه، فراموش‌کردن یک «AddScoped» روزی به خطای زمان اجرا تبدیل می‌شود.
//    هزینه‌اش یک بار اجرای Reflection در شروع برنامه است.
var applicationAssembly = typeof(ISender).Assembly;

foreach (var type in applicationAssembly.GetTypes().Where(IsConcrete))
{
    // هر هندلر با «واسط پایه» ثبت می‌شود (نه با نوع کلاس)، چون Sender همین واسط را جست‌وجو می‌کند.
    // این نکته‌ی ریز، منبع خطای رایجِ «هیچ هندلری برای X ثبت نشده است» است.
    foreach (var serviceType in type.GetInterfaces().Where(IsApplicationService))
        builder.Services.AddScoped(serviceType, type);
}

builder.Services.AddScoped<ISender, Sender>();

// ترتیب ثبت = ترتیب لایه‌ها از بیرون به درون: لاگ → اعتبارسنجی → هندلر
builder.Services.AddScoped(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
builder.Services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

// ۳) سیاست تخفیف از تنظیمات خوانده می‌شود: تغییر سیاست بدون کامپایل مجدد.
var discountPercent = builder.Configuration.GetValue("Pricing:DiscountPercent", 10);
builder.Services.AddSingleton<IDiscountPolicy>(_ => new PercentageDiscountPolicy(discountPercent));

// ۴) زیرساخت HTTP: ProblemDetails + نگاشت خطای دامنه + OpenAPI توکار .NET 10
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    // .NET 10: مستندات OpenAPI بدون Swashbuckle — مسیر: /openapi/v1.json
    app.MapOpenApi();
}

// ۵) آماده‌سازی پایگاه‌داده‌ها: هر ماژول، مهاجرت و داده‌ی اولیه‌ی خودش
await using (var scope = app.Services.CreateAsyncScope())
{
    var orderingDb = scope.ServiceProvider.GetRequiredService<AftabShopDbContext>();
    await orderingDb.Database.MigrateAsync();

    var catalogDb = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
    await catalogDb.Database.MigrateAsync();
    await CatalogSeeder.SeedAsync(catalogDb);
}

app.MapGet("/health", () => TypedResults.Ok(new { status = "ok", at = DateTimeOffset.UtcNow }))
    .WithTags("سلامت")
    .WithSummary("بررسی سلامت سرویس");

// ۶) ثبت خودکار پایانه‌ها: هر کلاس IEndpoint خودش را ثبت می‌کند.
foreach (var endpointType in typeof(Program).Assembly.GetTypes()
             .Where(type => typeof(IEndpoint).IsAssignableFrom(type) && type is { IsAbstract: false, IsInterface: false }))
{
    ((IEndpoint)Activator.CreateInstance(endpointType)!).MapEndpoint(app);
}

app.Run();

static bool IsConcrete(Type type)
    => type is { IsClass: true, IsAbstract: false } && !type.IsGenericTypeDefinition;

static bool IsApplicationService(Type interfaceType)
    => interfaceType.IsGenericType
       && interfaceType.GetGenericTypeDefinition() is var open
       && (open == typeof(IRequestHandler<,>)
           || open == typeof(IRequestValidator<>)
           || open == typeof(IDomainEventHandler<>)
           || open == typeof(IIntegrationEventHandler<>));

/// <summary>نشانگر عمومی Program برای تست‌های یکپارچه‌ی WebApplicationFactory (مرحله ۰۹).</summary>
public partial class Program;
