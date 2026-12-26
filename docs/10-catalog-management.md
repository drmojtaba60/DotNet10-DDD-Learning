# مرحله ۱۰ — مدیریت کاتالوگ و محصولات + احراز هویت JWT

> **مسیر:** `stages/10-catalog-management/`
> **تمرکز:** بستن شکاف «سمت نوشتن» در Bounded Context کاتالوگ، و باز کردن آن با یک مرز امنیتی واقعی (JWT + سیاست نقش).

---

## ۱. مسئله: مدل کامل بود، راه ورود نداشت

در پایان مرحله ۰۹ پروژه ۱۰۵ تست سبز داشت و هیچ‌کس نمی‌توانست یک کالا را **تغییر** دهد. وضعیت واقعی کاتالوگ:

| بخش | وضعیت پیش از مرحله ۱۰ |
|---|---|
| `Product` (Aggregate) | کامل: `Register`، `ChangePrice`، `TryReserve`/`Release`، `Restock`، `Deactivate` |
| هندلرهای ماژول | فقط یکی: `OrderPlacedStockReservationHandler` (مصرف‌کننده‌ی رویداد سفارش) |
| `ICatalogApi` | فقط خواندن: `GetPriceAsync`، `ListAsync`، `GetAvailableStockAsync` |
| `IProductRepository` | **وجود نداشت** — مخزن فقط برای سفارش ساخته شده بود |
| پایانه‌های HTTP | `GET /api/products` و `GET /api/products/{id}/stock` |
| تست‌های کاتالوگ | ۱۴ (دامنه + نگاشت + مصرف‌کننده) |

این یک بیماری رایج است: **مدل دامنه نوشته می‌شود، ولی «مسیر رسیدن به آن» فراموش می‌شود.**
Aggregate‌ای که هیچ use case به آن نمی‌رسد، فقط کد مرده‌ی گران‌قیمت است.

درس این مرحله در یک جمله:

> **قابلیت، یعنی فرمان + مرز + مجوز + تست. دامنه‌ی بدون فرمان، قابلیت نیست.**

---

## ۲. سمت نوشتن در BC کاتالوگ

سه تصمیم معماری، پیش از نوشتن اولین خط:

1. **فرمان‌ها داخل خود ماژول می‌مانند.** `RegisterProductCommand` هرگز از `AftabShop.Catalog` بیرون نمی‌رود؛
   لایه‌ی API فقط `ICatalogApi` را می‌شناسد (`R-19`).
2. **مخزن برای Aggregate Root.** `IProductRepository` در `Domain` تعریف و در `Persistence` پیاده می‌شود (`R-11`, `R-12`)؛
   خروجی‌اش `IQueryable` نیست، بلکه `FindAsync` / `ExistsBySkuAsync` / `AddAsync`.
3. **واحد کار مستقل.** کاتالوگ `ICatalogUnitOfWork` خودش را دارد؛ تراکنش و انتشار رویداد مال همان مرز است.

```csharp
// src/AftabShop.Catalog/Domain/IProductRepository.cs
public interface IProductRepository
{
    Task<Product?> FindAsync(ProductId id, CancellationToken cancellationToken = default);

    /// قاعده‌ی یکتایی در دامنه است، ولی «چگونه پرسیده شود» کار مخزن است.
    Task<bool> ExistsBySkuAsync(string sku, CancellationToken cancellationToken = default);

    Task AddAsync(Product product, CancellationToken cancellationToken = default);
}
```

```csharp
// src/AftabShop.Catalog/Application/Products/RegisterProduct/RegisterProduct.cs
public sealed record RegisterProductCommand(
    string Sku, string Title, decimal PriceAmount, string CurrencyCode, int InitialStock) : ICommand<Result<Guid>>;

public sealed class RegisterProductHandler(
    IProductRepository repository, ICatalogUnitOfWork unitOfWork, TimeProvider clock)
    : ICommandHandler<RegisterProductCommand, Result<Guid>>
{
    public Task<Result<Guid>> HandleAsync(RegisterProductCommand command, CancellationToken cancellationToken = default)
        => DomainErrorMapper.TryAsync(async () =>
        {
            var price = CatalogPrice.Create(command.PriceAmount, command.CurrencyCode);
            var sku = command.Sku.Trim().ToUpperInvariant();

            if (await repository.ExistsBySkuAsync(sku, cancellationToken))
                return Result.Failure<Guid>(ProductErrors.DuplicateSku(sku));

            var product = Product.Register(sku, command.Title, price, command.InitialStock, clock.GetUtcNow());

            await repository.AddAsync(product, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(product.Id.Value);
        });
}
```

توجه کنید هندلر **چه کاری نمی‌کند**: مبلغ را اعتبارسنجی نمی‌کند، کد کالا را نرمال نمی‌کند، موجودی را چک نمی‌کند.
همه‌ی این‌ها در `Product` و `CatalogPrice` است (`R-17`). هندلر فقط «هماهنگ می‌کند»: بارگذاری، تصمیم دامنه، ذخیره.

---

## ۳. ناورداهای تازه و کدهای خطای ماشین‌خوان

مرحله ۱۰ چند قاعده‌ی تازه به `Product` اضافه کرد — و مهم‌تر از آن، **نوع استثناها را اصلاح کرد**:

| قاعده | کد خطا | نوع | کد HTTP |
|---|---|---|---|
| کد کالا حداکثر ۲۰ نویسه و نرمال‌شده (UPPER/Trim) | `product.sku_too_long` | `InvariantViolationException` | ۴۰۰ |
| عنوان حداکثر ۳۰۰ نویسه | `product.title_too_long` | `InvariantViolationException` | ۴۰۰ |
| شارژ انبار بین ۱ و ۱۰٬۰۰۰ | `stock.restock_range` | `InvariantViolationException` | ۴۰۰ |
| سقف موجودی کالا ۱٬۰۰۰٬۰۰۰ عدد | `stock.overflow` | `BusinessRuleViolationException` | ۴۰۹ |
| واحد پول کالا پس از ثبت تغییر نمی‌کند | `product.currency_immutable` | `BusinessRuleViolationException` | ۴۰۹ |
| کد کالا یکتاست | `product.sku_exists` | `Error.Conflict` (Application) | ۴۰۹ |
| کالا یافت نشد | `product.not_found` | `Error.NotFound` | ۴۰۴ |

بدهی فنی که در همین مرحله پرداخت شد:

```diff
- public void Restock(int quantity, DateTimeOffset now)
- {
-     if (quantity < 1) throw new InvalidOperationException("...");
+ public void Restock(int quantity, DateTimeOffset now)
+ {
+     if (quantity is < 1 or > MaxRestockPerOperation)
+         throw new InvariantViolationException("stock.restock_range", "...");
+
+     if (AvailableStock + quantity > MaxStock)
+         throw new BusinessRuleViolationException("stock.overflow", "...");
```

`InvalidOperationException` هیچ ترجمه‌ای به `Error` نداشت؛ در نتیجه در API به **۵۰۰** تبدیل می‌شد — یعنی
«ورودی نامعتبر» به چشم سرور می‌آمد. `InvariantViolationException` ⇒ ۴۰۰ و `BusinessRuleViolationException` ⇒ ۴۰۹.
همچنین `Register` که قبلاً یک `StockReservedDomainEvent(…, 0, …)` تقلبی منتشر می‌کرد، حالا رویداد درست خودش را دارد:

```csharp
product.Raise(new ProductRegisteredDomainEvent(product.Id, normalizedSku, normalizedTitle, initialStock, now));
```

**درس:** رویدادی که نامش با معنایش نمی‌خواند، بدتر از رویداد نداشتن است؛ مصرف‌کننده‌ی آینده روی دروغ بنا می‌شود.

### قاعده‌ی «واحد پول تغییرناپذیر»

```csharp
if (!string.Equals(Price.CurrencyCode, price.CurrencyCode, StringComparison.OrdinalIgnoreCase))
    throw new BusinessRuleViolationException(
        "product.currency_immutable",
        $"واحد پول کالا ({Price.CurrencyCode}) قابل تغییر نیست؛ برای واحد پول دیگر کالای جدید ثبت کنید.");
```

چرا این قاعده در دامنه است و نه در اعتبارسنج لایه‌ی اپلیکیشن؟ چون به **وضعیت فعلی** Aggregate وابسته است.
اعتبارسنج فقط «شکل ورودی» را می‌بیند (منفی نبودن، سه‌حرفی بودن)؛ هر چیزی که به تاریخچه یا وضعیت نیاز دارد، ناوردای دامنه است.

---

## ۴. قرارداد عمومی ماژول، حالا نوشتنی

`ICatalogApi` مرز ماژول است و باید **پایدار** بماند. برای همین هم امضای متدهای نوشتن با `Result` است،
نه با استثنا: لایه‌ی HTTP می‌تواند بدون `try/catch` و بدون دانستن چیزی از دامنه، ۴۰۰/۴۰۴/۴۰۹ بسازد.

```csharp
public interface ICatalogApi
{
    // خواندن
    Task<CatalogProductPrice?> GetPriceAsync(Guid productId, string currencyCode, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CatalogProductSummary>> ListAsync(bool includeInactive = false, CancellationToken cancellationToken = default);
    Task<CatalogProductDetails?> FindAsync(Guid productId, CancellationToken cancellationToken = default);
    Task<int> GetAvailableStockAsync(Guid productId, CancellationToken cancellationToken = default);

    // نوشتن (مدیریت محصولات)
    Task<Result<Guid>> RegisterAsync(RegisterProductInput input, CancellationToken cancellationToken = default);
    Task<Result> ChangePriceAsync(Guid productId, decimal amount, string currencyCode, CancellationToken cancellationToken = default);
    Task<Result> ChangeTitleAsync(Guid productId, string title, CancellationToken cancellationToken = default);
    Task<Result<int>> RestockAsync(Guid productId, int quantity, CancellationToken cancellationToken = default);
    Task<Result> DeactivateAsync(Guid productId, CancellationToken cancellationToken = default);
    Task<Result> ActivateAsync(Guid productId, CancellationToken cancellationToken = default);
}
```

پیاده‌سازی، فقط ترجمه‌ی قرارداد به Commandهای داخلی است:

```csharp
public async Task<Result<Guid>> RegisterAsync(RegisterProductInput input, CancellationToken cancellationToken = default)
    => await sender.SendAsync(
        new RegisterProductCommand(input.Sku, input.Title, input.PriceAmount, input.CurrencyCode, input.InitialStock),
        cancellationToken);
```

نکته‌ی ظریف: `CatalogApi` از `ISender` استفاده می‌کند، پس همان خط لوله‌ی مرحله ۰۶ (لاگ، اعتبارسنجی) روی
فرمان‌های کاتالوگ هم اجرا می‌شود — بدون یک خط کد تکراری.

`RegisterProductInput` از نوع‌های ابتدایی (`string`, `decimal`, `int`) ساخته شده، نه از `Sku` و `CatalogPrice`؛
چون این یک **قرارداد بین‌ماژولی** است و نباید مصرف‌کننده را به مدل دامنه‌ی ما گره بزند (`R-18`).

---

## ۵. واحد کار کاتالوگ: ذخیره، بعد انتشار

```csharp
public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
{
    // رویدادها را قبل از Save جمع می‌کنیم؛ چون پس از Save موجودیت‌ها پاک می‌شوند.
    var domainEvents = dbContext.ChangeTracker.Entries<Product>()
        .Select(entry => entry.Entity)
        .OfType<IHasDomainEvents>()
        .SelectMany(entity => entity.DomainEvents)
        .ToList();

    var affectedRows = await dbContext.SaveChangesAsync(cancellationToken);

    if (domainEvents.Count > 0)
        await domainEventPublisher.PublishAsync(domainEvents, cancellationToken);   // پس از ذخیره

    foreach (var entry in dbContext.ChangeTracker.Entries<Product>())
        entry.Entity.ClearDomainEvents();

    return affectedRows;
}
```

**تفاوت آگاهانه با ماژول سفارش:** این‌جا Outbox نداریم. چه چیزی عوض می‌شود؟ پیامدها.
از دست رفتن «تغییر قیمت» با از دست رفتن «سفارش ثبت‌شده» یکی نیست. اگر روزی BC دیگری لازم داشت
از تغییر قیمت **مطمئن** مطلع شود، همان جدول `OutboxMessage` و همان تضمین At-least-once این‌جا هم تکرار می‌شود.

> **درس اصلی:** الگو را در هر مرزی که سود دارد تکرار می‌کنیم؛ یک «الگوی مرکزی مشترک» نمی‌سازیم که همه به آن وابسته شوند.

---

## ۶. احراز هویت JWT و سیاست نقش `Admin`

### چرا JWT و نه یک کلید ساده در هدر؟

| کلید ثابت در هدر | JWT |
|---|---|
| نمی‌فهمیم **چه کسی** درخواست داده | هویت (`sub`، `name`) همراه توکن است |
| نمی‌فهمیم **چه نقشی** دارد | نقش (`role`) ادعای امضاشده است، نه پارامتر ورودی |
| **تا کِی** معتبر است، معلوم نیست؛ برای لغو باید کلید را عوض کنیم و همه‌چیز بشکند | انقضا (`exp`) بخشی از اعتبارسنجی است |
| هر بار باید با دیتابیس مقایسه شود | بدون I/O و بی‌حالت (stateless) قابل بررسی است |

### سیم‌کشی در `Program.cs`

```csharp
var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();

if (string.IsNullOrWhiteSpace(jwtOptions.SigningKey))
{
    // در تولید، برنامه بدون کلید بالا نمی‌آید: fail fast بهتر از اجرای ناامن است.
    if (builder.Environment.IsProduction())
        throw new InvalidOperationException("Auth:SigningKey تنظیم نشده است؛ ...");

    jwtOptions.SigningKey = "aftabshop-development-only-signing-key-32bytes!";
}

if (Encoding.UTF8.GetByteCount(jwtOptions.SigningKey) < 32)
    throw new InvalidOperationException("Auth:SigningKey باید حداقل ۳۲ بایت (۲۵۶ بیت) باشد.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,      ValidIssuer = jwtOptions.Issuer,
        ValidateAudience = true,    ValidAudience = jwtOptions.Audience,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
        ValidateLifetime = true,               // توکن منقضی، مرده است
        ClockSkew = TimeSpan.FromSeconds(30),  // تحمل کوچک برای اختلاف ساعت
        RoleClaimType = ClaimTypes.Role,
    });

builder.Services.AddAuthorization(options =>
    options.AddPolicy(CatalogEndpoints.AdminPolicy, policy => policy.RequireRole("Admin")));

// ترتیب اجباری: اول شناخت هویت، بعد تصمیم مجوز.
app.UseAuthentication();
app.UseAuthorization();
```

### سیاست، تنها نقطه‌ی تصمیم

پایانه‌ها چیزی از «چه کسی مجاز است» نمی‌دانند؛ فقط به سیاست ارجاع می‌دهند:

```csharp
var admin = app.MapGroup("/api/admin/products")
    .WithTags("مدیریت کاتالوگ")
    .RequireAuthorization(AuthorizationPolicies.Admin);   // "Admin"
```

دو جداسازی، دو فایده‌ی متفاوت:
- **سیاست جدا** (`AuthorizationPolicies.Admin`): فردا اگر قاعده عوض شد («Admin یا CatalogManager»)، **یک خط** در
  `AddAuthorization` تغییر می‌کند، نه هشت پایانه.
- **مسیر جدا** (`/api/admin/products`): مرز امنیتی از روی URL خوانا می‌شود؛ لازم نیست برای فهمیدن
  «چه چیزی محافظت‌شده است» کد را باز کنید. نام سیاست هم در یک ثابت است تا تایپوی رشته‌ای به ۴۰۳ مرموز تبدیل نشود.

### پایانه‌ی توکن توسعه — و چرا خطرناک است

```csharp
// AuthEndpoints.cs — فقط در محیط Development سیم‌کشی می‌شود
if (endpointType == typeof(AuthEndpoints) && !app.Environment.IsDevelopment())
    continue;
```

`POST /api/auth/dev-token` با هدر `X-Dev-Key` یک توکن کوتاه‌عمر می‌دهد. برای آموزش و تست لازم است
(وگرنه باید یک IdP واقعی بالا بیاوریم)، ولی در تولید یعنی «هر کسی می‌تواند Admin شود».
به همین دلیل: **سیم‌کشی مشروط به محیط**، و کلید در `appsettings.Development.json`، نه در کد.
در تولید، توکن را یک Identity Provider (Entra ID، Keycloak، Auth0 …) صادر می‌کند و `JwtTokenService` حذف می‌شود؛
بخش «اعتبارسنجی» بدون تغییر می‌ماند.

---

## ۷. پایانه‌های مدیریتی

| متد و مسیر | دسترسی | کار | موفق | خطاهای ممکن |
|---|---|---|---|---|
| `GET /api/products` | عمومی | فهرست کالاهای فعال | ۲۰۰ | — |
| `GET /api/products/{id}` | عمومی | جزئیات کالا | ۲۰۰ | ۴۰۴ |
| `GET /api/products/{id}/stock` | عمومی | موجودی | ۲۰۰ | — |
| `GET /api/admin/products` | **Admin** | فهرست کامل (شامل خارج‌شده‌ها) | ۲۰۰ | ۴۰۱/۴۰۳ |
| `GET /api/admin/products/{id}` | **Admin** | جزئیات کالا برای صفحه‌ی مدیریت | ۲۰۰ | ۴۰۱/۴۰۳، ۴۰۴ |
| `POST /api/admin/products` | **Admin** | ثبت کالا | ۲۰۱ + `Location` | ۴۰۰، ۴۰۹ |
| `PATCH /api/admin/products/{id}` | **Admin** | تغییر عنوان و/یا قیمت | ۲۰۴ | ۴۰۰، ۴۰۴، ۴۰۹ |
| `POST /api/admin/products/{id}/restock` | **Admin** | شارژ انبار | ۲۰۰ (موجودی جدید) | ۴۰۰، ۴۰۴، ۴۰۹ |
| `POST /api/admin/products/{id}/deactivate` | **Admin** | خروج از فروش | ۲۰۴ | ۴۰۴ |
| `POST /api/admin/products/{id}/activate` | **Admin** | بازگشت به فروش | ۲۰۴ | ۴۰۴ |

> **بازبینی طراحی:** در نسخه‌ی اول این مرحله، پایانه‌های نوشتن هم زیر `/api/products` بودند و فقط با سیاست
> از خواندن جدا می‌شدند. در بازبینی، مسیر `/api/admin/products` انتخاب شد: دو گروه مسیر جدا،
> در دو فایل جدا (`CatalogEndpoints.cs` برای خواندن، `ProductAdminEndpoints.cs` برای نوشتن).

دو انتخاب طراحی که ارزش توضیح دارند:

- **`PATCH` و نه `PUT`:** «تغییر عنوان» و «تغییر قیمت» دو قصد جدا هستند. فرستادن کل شیء یعنی خطر
  بازنویسی ناخواسته‌ی فیلدهای دیگر. در `PATCH` هر فیلد خالی، «تغییر نده» معنا می‌دهد.
- **`POST …/deactivate` و `POST …/activate`، نه `PATCH { isActive }`:** این‌ها دو **گذار وضعیت** با
  مجوز، پیامد و رویداد جداگانه‌اند. `isActive: false` یک پرچم است؛ `deactivate` یک قصد کسب‌وکار.

```csharp
management.MapPost("/{productId:guid}/restock", async (
        Guid productId, RestockProductRequest request, ICatalogApi catalogApi, CancellationToken cancellationToken) =>
    {
        var result = await catalogApi.RestockAsync(productId, request.Quantity, cancellationToken);

        return result.ToHttpResult(availableStock => Results.Ok(new { productId, availableStock }));
    })
    .WithName("RestockProduct");
```

### اجرای دستی

```bash
TOKEN=$(curl -s -X POST http://localhost:5080/api/auth/dev-token \
  -H 'Content-Type: application/json' -H 'X-Dev-Key: aftabshop-dev-key' \
  -d '{"username":"mojtaba","role":"Admin"}' | python3 -c 'import json,sys; print(json.load(sys.stdin)["accessToken"])')

curl -X POST http://localhost:5080/api/admin/products -H "Authorization: Bearer $TOKEN" \
  -H 'Content-Type: application/json' \
  -d '{"sku":"ABK-2048","title":"کتاب تازه","priceAmount":390000,"currencyCode":"IRR","initialStock":10}'
```

---

## ۸. تست‌ها: ۱۰۵ → ۱۳۵

| پروژه | قبل | بعد | چه چیزی اضافه شد |
|---|---|---|---|
| `AftabShop.Domain.Tests` | ۴۵ | ۴۵ | — |
| `AftabShop.Application.Tests` | ۱۸ | ۱۸ | — |
| `AftabShop.Infrastructure.Tests` | ۱۴ | ۱۴ | — |
| `AftabShop.Catalog.Tests` | ۱۴ | **۳۴** | ۱۷ تست use case + ۳ تست دامنه‌ی تازه |
| `AftabShop.ArchitectureTests` | ۸ | ۸ | — |
| `AftabShop.Api.Tests` | ۶ | **۱۶** | ۱۰ تست امنیت و جریان مدیریت |
| **مجموع** | **۱۰۵** | **۱۳۵** | |

### چرا `CatalogTestHost` با DI واقعی؟

تست هندلر با `new RegisterProductHandler(fakeRepo, fakeUow)` زنجیره را نمی‌آزماید. اگر هندلر در DI ثبت نشود،
همه‌ی آن تست‌ها سبز می‌مانند و برنامه در اجرا می‌شکند. پس بستر تست، **همان اسکن DI** را تکرار می‌کند:

```csharp
foreach (var type in typeof(ICatalogUnitOfWork).Assembly.GetTypes()
             .Where(type => type is { IsClass: true, IsAbstract: false } && !type.IsGenericTypeDefinition))
{
    foreach (var serviceType in type.GetInterfaces().Where(IsPipelineContract))
        services.AddScoped(serviceType, type);
}
```

و `RecordingDomainEventPublisher` جای انتشار واقعی می‌نشیند تا بتوان درباره‌ی **انتشار و پاک‌سازی** رویداد Assert نوشت:

```csharp
[Fact]
public async Task رویدادهای_دامنه_پس_از_ذخیره_منتشر_و_سپس_پاک_می‌شوند()
{
    using var host = new CatalogTestHost();
    var productId = await host.SeedProductAsync();
    Assert.Single(host.Publisher.Published.OfType<ProductRegisteredDomainEvent>());

    await host.Api.ChangePriceAsync(productId, 500_000m, "IRR");
    await host.Api.DeactivateAsync(productId);

    Assert.Single(host.Publisher.Published.OfType<PriceChangedDomainEvent>());
    Assert.Single(host.Publisher.Published.OfType<ProductDeactivatedDomainEvent>());

    // اگر رویدادها پاک نمی‌شدند، ذخیره‌ی بعدی همان رویدادهای قدیمی را دوباره منتشر می‌کرد.
    Assert.Equal(0, host.Database.ChangeTracker.Entries<Domain.Product>()
        .Select(entry => entry.Entity.DomainEvents.Count).DefaultIfEmpty(0).Sum());
}
```

### تست مرز امنیتی (و یک نکته‌ی عملی WebApplicationFactory)

| تست | انتظار |
|---|---|
| `POST /api/admin/products` بدون توکن | ۴۰۱ |
| توکن با نقش `Customer` | ۴۰۳ |
| توکن با امضای جعلی | ۴۰۱ |
| توکن منقضی (ساخته‌شده در تست) | ۴۰۱ |
| `GET /api/products` بدون توکن | ۲۰۰ |

نکته‌ای که وقت زیادی گرفت و ارزشش را داشت: `Program` تنظیمات را **در همان لحظه‌ی راه‌اندازی** می‌خواند،
پیش از آن‌که `ConfigureAppConfiguration` کارخانه‌ی تست اعمال شود. پس هر تنظیمی که پیش از `builder.Build()`
خوانده می‌شود باید از راه **متغیر محیطی** برسد — همان روشی که در استقرار واقعی هم به کار می‌رود:

```csharp
static ApiFactory()
{
    Environment.SetEnvironmentVariable("ConnectionStrings__AftabCatalog", $"Data Source={CatalogDatabase}");
    Environment.SetEnvironmentVariable("Auth__SigningKey", TestSigningKey);
    Environment.SetEnvironmentVariable("Auth__DevApiKey", TestDevApiKey);
}
```

و یک نتیجه‌ی مهم: چون متغیر محیطی در سطح **پروسه** است، دو کارخانه‌ی موازی نمی‌توانند دو دیتابیس متفاوت داشته باشند.
پس همه‌ی تست‌های API در یک «مجموعه» (Collection) با یک کارخانه‌ی مشترک و یک جفت دیتابیس اجرا می‌شوند:

```csharp
[CollectionDefinition(Name)]
public sealed class ApiCollection : ICollectionFixture<ApiFactory> { public const string Name = "AftabShop API"; }
```

پیش از این اصلاح، تست‌ها روی فایل `aftabshop-catalog.db` در پوشه‌ی `bin` اجرا می‌شدند: داده‌ی اجرای قبلی
باقی می‌ماند، کد کالای تکراری می‌شد و تستی که باید سبز باشد قرمز می‌شد. تست ایزوله یعنی همین.

### دو تست شکننده که اصلاح شدند

**۱) تست موجودی به ترتیب اجرا وابسته بود.** چند تست کلاس، موجودی یک کالای مشترک را مصرف می‌کردند
و اگر موجودی به صفر می‌رسید، انتظار `stockBefore - 2` بی‌معنا می‌شد. حالا خود تست، کالای اختصاصی می‌سازد:

```csharp
var sku = $"ABK-{Interlocked.Increment(ref _skuSequence)}";     // قالب ABK-#### (قاعده‌ی دامنه‌ی سفارش)
var created = await admin.PostAsJsonAsync("/api/admin/products", new { sku, title = "کتاب تست موجودی",
    priceAmount = 450_000m, currencyCode = "IRR", initialStock = 10 });
```

**۲) دو قاعده‌ی بین‌BC که در تست لو رفتند** — و هر دو، درس واقعی این مرحله‌اند:

| چه چیزی لو رفت | چرا | نتیجه |
|---|---|---|
| قالب کد کالا در دو BC یکی نیست | دامنه‌ی سفارش `ABK-####` را اجباری می‌داند، کاتالوگ فقط طول را چک می‌کند | کالایی که در کاتالوگ معتبر است، ممکن است در سبد خرید رد شود |
| حداقل مبلغ سفارش | قاعده‌ی مرحله ۰۲ (`order.min_amount`) | کالای ارزان‌تر، سفارش را به ۴۰۹ می‌برد |

این‌ها باگ تست نیستند؛ **تفاوت مدل‌ها در دو Bounded Context** هستند و ACL دقیقاً همین‌جا خودش را نشان می‌دهد.

---

## ۹. دام‌ها (چیزهایی که در عمل وقت می‌گیرند)

| دام | نشانه | راه‌حل |
|---|---|---|
| فرمانی که به DI ثبت نشده | `هیچ هندلری برای «X» ثبت نشده است` در **زمان اجرا** | اسکن اسمبلی در `AddCatalog` + تستی که مسیر کامل را می‌آزماید |
| `InvalidOperationException` در دامنه | خطای ۵۰۰ برای ورودی نامعتبر | `InvariantViolationException` / `BusinessRuleViolationException` |
| کلید امضا در کد | توکن قابل جعل توسط هر کسی که کد را می‌بیند | پیکربندی + `fail fast` در Production |
| پایانه‌ی توکن توسعه در تولید | هر کسی می‌تواند Admin شود | سیم‌کشی مشروط به `IsDevelopment` |
| `clock.GetUtcNow()` درون هندلر | تست غیرقطعی | `TimeProvider` تزریق‌شده (`R-23`) |
| رویداد منتشرشده‌ی تکراری | `StockReserved` دوباره در ذخیره‌ی بعدی | جمع‌آوری رویدادها + `ClearDomainEvents` پس از انتشار |
| تست وابسته به ترتیب | سبز/قرمزِ تصادفی | هر تست، وضعیت خودش را بسازد (کالای اختصاصی) |
| تنظیمات کارخانه‌ی تست بی‌اثر | برنامه با دیتابیس پیش‌فرض و کلید پیش‌فرض بالا می‌آید | متغیر محیطی (`ConnectionStrings__…`, `Auth__…`) به‌جای `ConfigureAppConfiguration` |
| دو کارخانه‌ی موازی، یک متغیر محیطی | تست‌ها روی یک دیتابیس می‌نویسند | یک Collection با یک `ICollectionFixture<ApiFactory>` |
| کد کالای معتبر در کاتالوگ، نامعتبر در سفارش | افزودن قلم به سبد ۴۰۰ می‌دهد | قاعده‌ی «قالب کد» در سفارش سخت‌گیرانه است؛ در تست، `ABK-####` بساز |

---

## ۱۰. چک‌لیست پذیرش این مرحله

- [x] `dotnet test` → **۱۳۵ تست سبز** در ۶ پروژه (کاتالوگ ۳۴، API ۱۶).
- [x] `GET /api/products` بدون توکن کار می‌کند (خواندن عمومی).
- [x] `POST /api/admin/products` بدون توکن → ۴۰۱؛ با نقش `Customer` → ۴۰۳؛ با `Admin` → ۲۰۱.
- [x] کد کالای تکراری → ۴۰۹ با `code = product.sku_exists`.
- [x] شارژ انبار بیش از سقف → ۴۰۹ با `code = stock.overflow` (نه ۵۰۰).
- [x] تغییر واحد پول → ۴۰۹ با `code = product.currency_immutable`.
- [x] عملیات روی کالای ناموجود → ۴۰۴ برای همه‌ی پنج فرمان.
- [x] خروج از فروش: کالا از فهرست عمومی حذف و در `GET /api/admin/products` می‌ماند؛ بازگشت، آن را برمی‌گرداند.
- [x] رویدادهای `ProductRegistered` و `ProductDeactivated` پس از ذخیره منتشر و سپس پاک می‌شوند.
- [x] بیلد بدون هشدار (`0 Warning(s)`) — آسیب‌پذیری گذرای `Microsoft.Bcl.Cryptography` با پین صریح بسته شد.
- [x] تگ `stage-10` روی همین وضعیت.

---

## ۱۱. قوانین DDD که این مرحله اجرا می‌کند

| شناسه | قانون | اجرای مشخص در این مرحله |
|---|---|---|
| `R-01` | زبان فراگیر | `Deactivate`/`Activate`/`Restock` — نه `SetActive(false)` |
| `R-03` | مدل غنی، نه آنمیک | همه‌ی گذارها متد Aggregate‌اند؛ هندلر فقط هماهنگ می‌کند |
| `R-08` | ناوردا همیشه برقرار | سقف انبار، طول کد کالا، یکتایی SKU، تغییرناپذیری واحد پول |
| `R-09` | شیء ارزشی تغییرناپذیر | `CatalogPrice.Create` تنها راه ساخت قیمت |
| `R-11` | Repository فقط برای Aggregate Root | `IProductRepository` برای `Product`؛ نه برای اجزای درونی |
| `R-12` | Repository بدون `IQueryable` | `FindAsync`, `ExistsBySkuAsync`, `AddAsync` |
| `R-13` | رویداد = گذشته و تغییرناپذیر | `ProductRegisteredDomainEvent`, `ProductDeactivatedDomainEvent` |
| `R-14` | رویداد دامنه درون، یکپارچه بیرون | Commandهای کاتالوگ هیچ رویداد یکپارچه‌ای نمی‌سازند |
| `R-17` | قواعد کسب‌وکار در دامنه | «واحد پول تغییر نمی‌کند» در `Product`، نه در Handler |
| `R-18` | هر BC مدل خودش را دارد | ورودی قرارداد با `string`/`decimal`، نه `Sku`/`CatalogPrice` |
| `R-19` | مرز با قرارداد عمومی | API فقط `ICatalogApi` را می‌شناسد |
| `R-22` | خطای قابل انتظار ≠ استثنا | `Result` تا لبه‌ی HTTP؛ ۴۰۴/۴۰۹ به‌جای `try/catch` |
| `R-23` | زمان را تزریق کن | `TimeProvider` در همه‌ی هندلرهای تازه |
| `R-24` | تست بدون زیرساخت | ۳ تست دامنه‌ی تازه بدون دیتابیس |
| `R-25` | معماری را قفل کن | تست‌های مرز امنیتی و وابستگی‌ها سبز ماندند |
| — | **مرز امنیتی** (فراتر از DDD) | JWT + سیاست `Admin`؛ «قابلیت، یعنی فرمان + مرز + مجوز + تست» |

---

## ۱۲. آنچه عمداً انجام نشد

| موضوع | چرا نه | چه زمانی لازم می‌شود |
|---|---|---|
| مدیریت کاربران و ثبت‌نام | موضوع هویت، نه DDD؛ IdP واقعی جایش است | پیش از تولید |
| Refresh Token / لغو توکن | نیاز به ذخیره‌سازی وضعیت و چرخه‌ی عمر توکن | اپلیکیشن واقعی با نشست طولانی |
| Outbox در کاتالوگ | پیامد از دست رفتن «تغییر قیمت» در حد نیاز Outbox نیست | وقتی BC دیگری به تغییر قیمت وابسته شود |
| حذف کالا (Hard Delete) | کالایی که در سفارش‌های قبلی آمده، حذف نمی‌شود؛ خارج از فروش می‌شود | هیچ‌وقت (تصمیم آگاهانه) |
| دسته‌بندی و تصاویر کالا | گسترش مدل، نه گسترش معماری | مرحله‌ی بعدی دوره |

> **جمع‌بندی:** مرحله ۱۰ چیزی به معماری اضافه نکرد که در نُه مرحله‌ی قبل نبود؛ آن را **کامل** کرد.
> دامنه‌ای که فرمان ندارد، مرز امنیتی ندارد و تست ندارد، در نمودار زیباست و در عمل بی‌فایده.
