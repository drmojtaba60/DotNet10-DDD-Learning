# مرحله ۰۹ — استراتژی تست، تست معماری و استقرار

> **مسیر:** `stages/09-testing-and-delivery/`
> **تمرکز:** قفل‌کردن معماری با تست و تحویل قابل‌اجرا (Docker + CI).

---

> این سند، وضعیت **مرحله ۰۹** را ثبت می‌کند. مرحله ۱۰ (مدیریت محصولات) شمار تست‌ها را به ۱۳۵ می‌رساند؛
> جدول کامل در [`10-catalog-management.md`](10-catalog-management.md).

## ۱. هرم تست پروژه (۱۰۵ تست، همه سبز)

| لایه | پروژه | تعداد | زمان | چه چیزی را می‌گیرد |
|---|---|---|---|---|
| دامنه | `AftabShop.Domain.Tests` | ۴۵ | ~۰٫۳s | ناورداها، گردش وضعیت، تخفیف، Specification |
| اپلیکیشن | `AftabShop.Application.Tests` | ۱۸ | ~۰٫۴s | موارد استفاده، Dispatcher، Behaviors |
| زیرساخت | `AftabShop.Infrastructure.Tests` | ۱۴ | ~۲s | نگاشت EF، Unit of Work، Outbox، Read Model |
| کاتالوگ | `AftabShop.Catalog.Tests` | ۱۴ | ~۲s | دامنه‌ی کاتالوگ، مصرف‌کننده idempotent، ACL |
| معماری | `AftabShop.ArchitectureTests` | ۸ | ~۰٫۱s | **مرزها و قانون وابستگی** |
| یکپارچه | `AftabShop.Api.Tests` | ۶ | ~۸s | از HTTP تا دیتابیس (جریان کامل) |

```
        ▲ ۶ تست یکپارچه (کند، واقعی)
       ▲▲ ۸ تست معماری (سریع، محافظ)
      ▲▲▲ ۲۸ تست زیرساخت/ماژول (نگاشت و مصرف‌کننده)
    ▲▲▲▲▲ ۶۳ تست دامنه و اپلیکیشن (سریع، ایزوله)
```

> **قاعده:** هرچه پایین‌تر، بیشتر و سریع‌تر. اگر برای تست یک قاعده‌ی کسب‌وکار به دیتابیس نیاز دارید،
> مدل شما به زیرساخت آلوده شده است.

---

## ۲. تست معماری: قانونی که کامپایلر نمی‌گیرد

```csharp
[Fact]
public void دامنه_ی_سفارش_به_زیرساخت_و_اپلیکیشن_وابسته_نیست()
{
    var references = ReferencedAssemblyNames(OrderingDomain).ToList();

    Assert.Contains("AftabShop.SharedKernel", references);
    Assert.DoesNotContain("AftabShop.Application", references);
    Assert.DoesNotContain("Microsoft.EntityFrameworkCore", references);
    Assert.DoesNotContain("Microsoft.AspNetCore", references);
}

[Fact]
public void تنها_پروژه_ی_مبدل_هر_دو_طرف_را_می_بیند()
{
    Assert.Contains("AftabShop.Catalog", ReferencedAssemblyNames(Integration));
    Assert.DoesNotContain("AftabShop.Catalog", ReferencedAssemblyNames(Infrastructure));
    Assert.DoesNotContain("AftabShop.Catalog", ReferencedAssemblyNames(Application));
}
```

و دو تست که «نشت ناوردا» را می‌گیرند:

```csharp
[Fact] public void همه_ی_Aggregate_ها_sealed_هستند() { ... }

[Fact]
public void دارایی_های_دامنه_setter_عمومی_ندارند()   // ← اگر روزی کسی public set بگذارد، CI می‌شکند
```

**چرا این تست‌ها ارزشمندند؟** معماری در ماه سوم پروژه به‌آرامی خراب می‌شود، نه یک‌باره.
این ۸ تست، ۸ سد در برابر «فقط یک استثنا» هستند.

> بدون NetArchTest هم می‌شود: `Assembly.GetReferencedAssemblies()` + Reflection = ۱۵۰ خط خوانا.
> برای پروژه‌های بزرگ‌تر، NetArchTest یا ArchUnitNET گزینه‌های خوبی هستند.

---

## ۳. تست یکپارچه با `WebApplicationFactory`

```csharp
public sealed class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string _orderingDatabase = Path.Combine(Path.GetTempPath(), $"aftab-order-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:AftabShop"] = $"Data Source={_orderingDatabase}",
            ["ConnectionStrings:AftabCatalog"] = $"Data Source={_catalogDatabase}",
        }));
    }
}
```

| تصمیم | دلیل |
|---|---|
| پایگاه‌داده‌ی فایل موقت (SQLite) | هم واقعی است، هم ایزوله؛ `InMemory` provider رفتار SQLite را شبیه‌سازی نمی‌کند |
| اجرای `Program` واقعی | خط لوله، DI، مهاجرت و Hosted Service همه آزموده می‌شوند |
| نام فایل یکتا برای هر اجرا | تست‌ها به هم وابسته نمی‌شوند |

نمونه‌ی تست جریان کامل + رزرو موجودی بین دو Context:

```csharp
[Fact]
public async Task قیمت_از_کاتالوگ_خوانده_می_شود_و_موجودی_پس_از_ثبت_سفارش_کم_می_شود()
{
    var stockBefore = await GetStockAsync(client, SampleProduct);
    var orderId = await CreateOrderAsync(client);
    await client.PostAsJsonAsync($"/api/orders/{orderId}/lines", new { productId = SampleProduct, quantity = 2 });
    await client.PostAsJsonAsync($"/api/orders/{orderId}/place", ValidAddress);

    // رزرو از مسیر «Outbox + پردازشگر پس‌زمینه» انجام می‌شود ⇒ انتظار با مهلت
    var stockAfter = await WaitForStockAsync(client, SampleProduct, expected: stockBefore - 2);

    Assert.Equal(stockBefore - 2, stockAfter);
}
```

> **نکته‌ی صادقانه:** این تست زمان‌محور است (پردازشگر هر ۵ ثانیه). در CI پایدار است چون مهلت ۱۵ ثانیه دارد،
> اما در پروژه‌های بزرگ‌تر بهتر است `OutboxProcessor` را مستقیم صدا بزنید یا گذرگاه را Mock کنید.

---

## ۴. استقرار: Docker

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
COPY src/AftabShop.Api/*.csproj src/AftabShop.Api/
RUN dotnet restore src/AftabShop.Api/AftabShop.Api.csproj     # کش Restore
COPY src/ src/
RUN dotnet publish src/AftabShop.Api/AftabShop.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
ENV ASPNETCORE_URLS=http://+:8080 \
    ConnectionStrings__AftabShop="Data Source=/data/aftabshop.db" \
    ConnectionStrings__AftabCatalog="Data Source=/data/aftabshop-catalog.db"
USER app
VOLUME ["/data"]
ENTRYPOINT ["dotnet", "AftabShop.Api.dll"]
```

```bash
docker compose up --build
curl http://localhost:5080/health
curl http://localhost:5080/api/products
```

چند نکته‌ی عملی:

- **کپی پروژه‌ها پیش از `restore`**: با تغییر یک فایل `.cs`، لایه‌ی Restore در کش می‌ماند و بیلد چند ثانیه‌ای می‌شود.
- **`USER app`**: اجرا با root در کانتینر، یک آسیب‌پذیری واقعی است.
- **`/data` به‌عنوان volume**: SQLite نیاز به دیسک پایدار دارد؛ بدون volume، داده با هر بازاستقرار پاک می‌شود.
- **دو فایل دیتابیس**: همان مرز دو Bounded Context؛ در تولید می‌توان هر کدام را به یک سرور جدا برد.

---

## ۵. CI (GitHub Actions)

```yaml
- run: dotnet build AftabShop.slnx -c Release /p:TreatWarningsAsErrors=true
- run: dotnet test  AftabShop.slnx -c Release --no-build
- run: |
    dotnet tool install --global dotnet-ef --version 10.*
    dotnet ef migrations has-pending-model-changes -p src/AftabShop.Infrastructure
    dotnet ef migrations has-pending-model-changes -p src/AftabShop.Catalog
- run: docker build -t aftabshop-api:ci .
```

خط `migrations has-pending-model-changes` یک محافظ ارزان و بسیار مؤثر است:
اگر کسی مدل را تغییر دهد و مهاجرت را فراموش کند، CI پیش از ادغام می‌شکند.

---

## ۶. آنچه در این مرحله «عمداً» انجام نشد

| موضوع | چرا نه | چه زمانی لازم می‌شود |
|---|---|---|
| میکروسرویس | دو BC در یک پروسه، با مرزهای واقعی؛ جداکردن فیزیکی وقتی لازم است که تیم/مقیاس جدا شود | رشد تیم‌ها |
| Event Sourcing | پیچیدگی زیاد برای این دامنه؛ Outbox کافی است | نیاز به بازپخش تاریخچه |
| بروکر واقعی (RabbitMQ/Kafka) | گذرگاه درون‌پروسه‌ای با همان قرارداد | چند نمونه از سرویس |
| OpenTelemetry | ساختار آماده است (`LoggingBehavior`, `traceId`) | تولید واقعی |
| احراز هویت/مجوز | موضوع امنیت، خارج از تمرکز DDD | همیشه، پیش از تولید |
| Kubernetes | Docker Compose برای نمونه کافی است | مقیاس و HA |

این جدول بخشی از مستندات است، نه اعتراف: **تصمیم نگرفتن آگاهانه** با «فراموش کردن» یکی نیست.

---

## ۷. جمع‌بندی مسیر ۹ مرحله‌ای

| مرحله | دستاورد اصلی |
|---|---|
| ۰۱ | مدل دامنه‌ی خالص با ناورداهای تضمین‌شده |
| ۰۲ | قواعد نام‌دار و قابل ترکیب + سرویس دامنه |
| ۰۳ | موارد استفاده با پورت‌ها و `Result` |
| ۰۴ | نگاشت مدل غنی به دیتابیس + Unit of Work |
| ۰۵ | لبه‌ی نازک HTTP با ProblemDetails |
| ۰۶ | CQRS، Pipeline و Read Model |
| ۰۷ | رویداد قابل‌اعتماد با Outbox |
| ۰۸ | دو Bounded Context با ACL و مصرف‌کننده‌ی idempotent |
| ۰۹ | محافظ معماری، تست یکپارچه و استقرار |

**بزرگ‌ترین درس:** DDD مجموعه‌ای از الگوها نیست؛ **مدیریت مرزها** است.
اگر مرزها درست باشند، بیشتر تصمیم‌های دیگر (Aggregate، رویداد، CQRS، Outbox) خودشان را تحمیل می‌کنند.
