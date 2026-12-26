using AftabShop.Api.Endpoints;
using AftabShop.Api.Http;
using AftabShop.Application.Ordering.Orders.AddOrderLine;
using AftabShop.Application.Ordering.Orders.CancelOrder;
using AftabShop.Application.Ordering.Orders.ChangeOrderLineQuantity;
using AftabShop.Application.Ordering.Orders.CreateOrder;
using AftabShop.Application.Ordering.Orders.Lifecycle;
using AftabShop.Application.Ordering.Orders.PlaceOrder;
using AftabShop.Application.Ordering.Orders.Queries;
using AftabShop.Application.Ordering.Orders.RemoveOrderLine;
using AftabShop.Domain.Ordering.Policies;
using AftabShop.Infrastructure.DependencyInjection;
using AftabShop.Infrastructure.Persistence;
using AftabShop.Infrastructure.Persistence.Seed;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("AftabShop") ?? "Data Source=aftabshop.db";

// ۱) زیرساخت: پورت‌ها به پیاده‌سازی‌های EF Core وصل می‌شوند
builder.Services.AddInfrastructure(connectionString);

// ۲) «ریشه‌ی ترکیب» (Composition Root) لایه‌ی اپلیکیشن.
//    ثبت صریح و دستی، به‌جای اسکن انعکاسی: خوانا، قابل جست‌وجو و بدون جادو.
//    (در مرحله ۰۶ این ثبت‌ها با یک Dispatcher و اسکن خودکار جایگزین می‌شوند.)
builder.Services.AddScoped<CreateOrderHandler>();
builder.Services.AddScoped<AddOrderLineHandler>();
builder.Services.AddScoped<ChangeOrderLineQuantityHandler>();
builder.Services.AddScoped<RemoveOrderLineHandler>();
builder.Services.AddScoped<PlaceOrderHandler>();
builder.Services.AddScoped<CancelOrderHandler>();
builder.Services.AddScoped<ConfirmOrderHandler>();
builder.Services.AddScoped<ShipOrderHandler>();
builder.Services.AddScoped<DeliverOrderHandler>();
builder.Services.AddScoped<GetOrderHandler>();
builder.Services.AddScoped<GetCustomerOrdersHandler>();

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

// ۵) آماده‌سازی پایگاه‌داده: مهاجرت + داده‌ی اولیه‌ی کاتالوگ
await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AftabShopDbContext>();
    await dbContext.Database.MigrateAsync();
    await DatabaseSeeder.SeedAsync(dbContext);
}

app.MapGet("/health", () => TypedResults.Ok(new { status = "ok", at = DateTimeOffset.UtcNow }))
    .WithTags("سلامت")
    .WithSummary("بررسی سلامت سرویس");

// ۶) ثبت خودکار پایانه‌ها: هر کلاس IEndpoint خودش را ثبت می‌کند.
//    مزیت: افزودن قابلیت جدید، Program.cs را تغییر نمی‌دهد.
foreach (var endpointType in typeof(Program).Assembly.GetTypes()
             .Where(type => typeof(IEndpoint).IsAssignableFrom(type) && type is { IsAbstract: false, IsInterface: false }))
{
    ((IEndpoint)Activator.CreateInstance(endpointType)!).MapEndpoint(app);
}

app.Run();

/// <summary>نشانگر عمومی Program برای تست‌های یکپارچه‌ی WebApplicationFactory (مرحله ۰۹).</summary>
public partial class Program;
