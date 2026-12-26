using System.Reflection;
using System.Security.Claims;
using System.Text;
using AftabShop.Api.Auth;
using AftabShop.Api.Endpoints;
using AftabShop.Api.Http;
using AftabShop.Application.Abstractions;
using AftabShop.Application.Cqrs;
using AftabShop.Domain.Ordering.Policies;
using AftabShop.Catalog;
using AftabShop.Catalog.Persistence;
using AftabShop.Infrastructure.DependencyInjection;
using AftabShop.Integration;
using AftabShop.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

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

// ۵) احراز هویت JWT + مجوز نقش‌محور (مرحله ۱۰)
//    چرا JWT و نه کلید ساده در هدر؟ چون کلید ثابت، «هویت» ندارد: نمی‌فهمیم چه کسی، با چه نقشی،
//    تا کِی دسترسی دارد. توکن سه چیز را با خود می‌آورد: هویت (sub)، نقش (role) و انقضا (exp).
var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();

if (string.IsNullOrWhiteSpace(jwtOptions.SigningKey))
{
    // در تولید، برنامه بدون کلید بالا نمی‌آید: fail fast بهتر از اجرای ناامن است.
    if (builder.Environment.IsProduction())
        throw new InvalidOperationException("Auth:SigningKey تنظیم نشده است؛ برنامه در محیط Production بدون کلید امضا اجرا نمی‌شود.");

    jwtOptions.SigningKey = "aftabshop-development-only-signing-key-32bytes!";
}

if (Encoding.UTF8.GetByteCount(jwtOptions.SigningKey) < 32)
    throw new InvalidOperationException("Auth:SigningKey باید حداقل ۳۲ بایت (۲۵۶ بیت) باشد.");

builder.Services.AddSingleton<Microsoft.Extensions.Options.IOptions<JwtOptions>>(
    Microsoft.Extensions.Options.Options.Create(jwtOptions));
builder.Services.AddSingleton<JwtTokenService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
            ValidateLifetime = true,               // توکن منقضی، مرده است
            ClockSkew = TimeSpan.FromSeconds(30),  // تحمل کوچک برای اختلاف ساعت
            RoleClaimType = ClaimTypes.Role,
        };
    });

builder.Services.AddAuthorization(options =>
{
    // سیاست «Admin» تنها جای تصمیم درباره‌ی دسترسی است؛ پایانه‌ها فقط به آن ارجاع می‌دهند.
    options.AddPolicy(CatalogEndpoints.AdminPolicy, policy => policy.RequireRole("Admin"));
});

var app = builder.Build();

app.UseExceptionHandler();

// ترتیب اجباری: اول شناخت هویت، بعد تصمیم مجوز.
app.UseAuthentication();
app.UseAuthorization();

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
    // پایانه‌ی صدور توکن توسعه هرگز در محیط‌های غیر Development سیم‌کشی نمی‌شود.
    if (endpointType == typeof(AuthEndpoints) && !app.Environment.IsDevelopment())
        continue;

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
