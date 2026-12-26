# مرحله ۰۸ — مرزهای Bounded Context، Shared Kernel و لایه‌ی مبدل (ACL)

> **مسیر:** `stages/08-bounded-contexts-acl/`
> **تمرکز:** از یک مدل بزرگ به **دو مدل مستقل** که فقط از طریق قرارداد با هم حرف می‌زنند.

---

## ۱. Bounded Context دوم: کاتالوگ

تا مرحله ۰۷، «کالا» در سیستم ما فقط یک جدول ساده (`Products`) بود که قیمت می‌داد.
اکنون کاتالوگ یک Bounded Context واقعی می‌شود با دامنه‌ی خودش:

```
AftabShop.Catalog/
├── Domain/            Product (Aggregate) · CatalogPrice (VO) · ProductId · رویدادها
├── Application/       OrderPlacedStockReservationHandler (مصرف‌کننده‌ی idempotent)
├── Contracts/         ICatalogApi + DTOهای قرارداد عمومی
└── Persistence/       CatalogDbContext · Migrations · CatalogApi · CatalogSeeder
```

### مدل کاتالوگ، عمداً با مدل سفارش متفاوت است

| مفهوم | در سفارش | در کاتالوگ | چرا |
|---|---|---|---|
| مبلغ | `Money` با عملگرهای جمع/تفریق و قاعده‌ی واحد پول | `CatalogPrice` با فقط `Amount` + `CurrencyCode` | کاتالوگ به جمع مبالغ نیازی ندارد |
| هویت کالا | `ProductRef` (عکس فوری) | `Product` (Aggregate با موجودی) | یعنی «ارجاع» در برابر «مالکیت» |
| موجودی | نمی‌داند | مالک است | اصل «نویسنده‌ی واحد» (Single Writer) |

> **خطای رایج:** ساختن یک `Product` مشترک بین دو BC. نتیجه: یک مدل چاق که همه به آن وابسته‌اند،
> هیچ‌کس نمی‌تواند تغییرش دهد و در نهایت به مدل آنمیک مشترک می‌رسید.

---

## ۲. گران‌ترین تصمیم این مرحله: Shared Kernel

`Entity`, `AggregateRoot`, `ValueObject`, `DomainEvent`, `DomainException` تا مرحله ۰۷ داخل `AftabShop.Domain` بودند.
اگر کاتالوگ می‌خواست از آن‌ها استفاده کند، به دامنه‌ی **سفارش** وابسته می‌شد — یک وابستگی غلط.

راه‌حل: استخراج `AftabShop.SharedKernel`:

```
AftabShop.SharedKernel/          ← فقط Building Blocks و Exceptions
├── BuildingBlocks: Entity, AggregateRoot, ValueObject, DomainEvent, Specification, BusinessRule, Guard
└── Exceptions: DomainException, InvariantViolationException, BusinessRuleViolationException
```

**قاعده‌ی سخت برای Shared Kernel:** فقط چیزهایی که «تصمیم دامنه‌ای» نیستند. هر نوع دامنه‌ای
(`Order`, `Product`, `Money`) داخل Shared Kernel یعنی بازگشت به «مدل مشترک» و از دست دادن استقلال BCها.

| در Shared Kernel ✓ | در Shared Kernel ✗ |
|---|---|
| `Entity<TId>`, `ValueObject` | `Order`, `Product`, `Money` |
| `DomainException` و انواع آن | `OrderStatus`, `CatalogPrice` |
| `Specification<T>`, `BusinessRule<T>` | `OrderPlacementRules` |

هزینه‌ی این جداسازی: یک بازآرایی در همه‌ی `using`ها. سود: هر BC می‌تواند مستقل تکامل یابد.

---

## ۳. ارتباط دو BC: فقط از راه قرارداد

```csharp
// AftabShop.Catalog/Contracts/ICatalogApi.cs  ← قرارداد عمومی ماژول
public interface ICatalogApi
{
    Task<CatalogProductPrice?> GetPriceAsync(Guid productId, string currencyCode, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CatalogProductSummary>> ListAsync(CancellationToken cancellationToken = default);
    Task<int> GetAvailableStockAsync(Guid productId, CancellationToken cancellationToken = default);
}
```

هیچ‌کس بیرون از ماژول به `Product` یا `CatalogDbContext` دسترسی ندارد. حتی پایانه‌های HTTP کاتالوگ
از `ICatalogApi` استفاده می‌کنند، نه از DbContext.

---

## ۴. لایه‌ی مبدل (Anti-Corruption Layer)

```
Ordering (Application)                  Integration                    Catalog
┌──────────────────────┐        ┌────────────────────────┐      ┌──────────────────┐
│ IProductPriceProvider│◄───────│CatalogProductPriceProvider│───►│ ICatalogApi      │
│ (پورت سفارش)         │        │ (ترجمه‌ی دو مدل)        │      │ (قرارداد عمومی)  │
└──────────────────────┘        └────────────────────────┘      └──────────────────┘
   Money, Sku, ProductRef            decimal + string                CatalogPrice
```

```csharp
public sealed class CatalogProductPriceProvider(ICatalogApi catalogApi) : IProductPriceProvider
{
    public async Task<ProductPrice?> FindAsync(Guid productId, Currency currency, CancellationToken cancellationToken = default)
    {
        var price = await catalogApi.GetPriceAsync(productId, currency.Code, cancellationToken);
        if (price is null) return null;

        return new ProductPrice(
            price.ProductId,
            Sku.Create(price.Sku),
            price.Title,
            Money.Create(price.Amount, currency));
    }
}
```

سه جای ممکن برای این کلاس، و چرا «پروژه‌ی جدا» انتخاب شد:

| مکان | مشکل |
|---|---|
| داخل Ordering.Application | وابستگی Application سفارش به ماژول کاتالوگ ⇒ مرز شکست |
| داخل Catalog | کاتالوگ از وجود سفارش باخبر می‌شود ⇒ مرز شکست |
| **پروژه‌ی `AftabShop.Integration`** ✓ | تنها جایی که هر دو طرف را می‌بیند؛ Api آن را سیم‌کشی می‌کند |

**سود عملی:** اگر فردا کاتالوگ به یک میکروسرویس با gRPC تبدیل شود، فقط همین یک کلاس عوض می‌شود.

---

## ۵. مصرف‌کننده‌ی idempotent: کاتالوگ و رویداد `OrderPlaced`

```csharp
public sealed class OrderPlacedStockReservationHandler(
    CatalogDbContext dbContext,
    TimeProvider clock,
    ILogger<OrderPlacedStockReservationHandler> logger) : IIntegrationEventHandler<OrderPlacedIntegrationEvent>
{
    public async Task HandleAsync(OrderPlacedIntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
    {
        if (await dbContext.ProcessedIntegrationEvents.AnyAsync(p => p.EventId == integrationEvent.EventId, cancellationToken))
        {
            logger.LogInformation("رویداد {EventId} قبلاً پردازش شده بود؛ تکرار نادیده گرفته شد.", integrationEvent.EventId);
            return;
        }

        foreach (var item in integrationEvent.Items)
        {
            var product = await dbContext.Products.FirstOrDefaultAsync(p => p.Id == ProductId.From(item.ProductId), cancellationToken);
            if (product is null || !product.TryReserve(item.Quantity, clock.GetUtcNow()))
                logger.LogWarning("کمبود موجودی/کالای ناموجود برای {ProductId}", item.ProductId);
        }

        dbContext.ProcessedIntegrationEvents.Add(new ProcessedIntegrationEvent
        {
            EventId = integrationEvent.EventId,
            EventName = integrationEvent.EventName,
            ProcessedOn = clock.GetUtcNow(),
        });

        await dbContext.SaveChangesAsync(cancellationToken);   // تغییر داده + علامت پردازش، با هم
    }
}
```

سه تصمیم دامنه‌ای مهم:

1. **کمبود موجودی، خطا نیست.** `TryReserve` مقدار `false` برمی‌گرداند و رویداد `StockShortage` می‌سازد.
   فروشگاه می‌تواند تصمیم بگیرد (پیش‌فروش، اعلان به مشتری، لغو). پرتاب Exception این تصمیم را از بین می‌برد.
2. **رزرو و علامت پردازش در یک `SaveChanges`.** پس «رزرو انجام شد ولی علامت ثبت نشد» ممکن نیست.
3. **نبود کالا باعث شکست کل رویداد نمی‌شود.** یک قلم ناموجود نباید بقیه‌ی سفارش را زمین بزند.

---

## ۶. اجرای واقعی: جریان کامل دو Context

```bash
GET /api/products/{id}/stock      →  {"availableStock": 12}
POST /api/orders                  →  {"orderId": "...", "number": "ORD-20261226-0001"}
POST /api/orders/{id}/lines       →  کالا با quantity=3 (قیمت از کاتالوگ، از طریق ACL)
POST /api/orders/{id}/place       →  {"status": "Placed", "payableTotal": 1215000}
     ... OutboxProcessor (هر ۵ ثانیه) → رویداد OrderPlacedIntegrationEvent
     ... OrderPlacedStockReservationHandler در ماژول کاتالوگ → TryReserve(3)
GET /api/products/{id}/stock      →  {"availableStock": 9}      ✅ ۱۲ − ۳
log: رویداد OrderPlacedIntegrationEvent برای مصرف‌کننده‌ها منتشر شد.
```

این ۳ واحد کاهش موجودی، نتیجه‌ی **پنج** مفهوم است: رویداد یکپارچه‌سازی، Outbox، پردازشگر پس‌زمینه،
قرارداد عمومی ماژول، و مصرف‌کننده‌ی idempotent. هیچ‌کدام بدون دیگری کامل نیست.

---

## ۷. تست‌های این مرحله (۱۴ تست کاتالوگ، مجموع ۹۲)

| تست | نکته |
|---|---|
| رزرو/کمبود/برگشت/شارژ موجودی | قواعد دامنه‌ی کاتالوگ، بدون دیتابیس |
| قیمت نامعتبر / واحد پول ناشناخته | ناورداهای `CatalogPrice` |
| مصرف‌کننده موجودی را رزرو می‌کند | جریان پایه |
| **مصرف‌کننده idempotent است** | دو بار همان رویداد ⇒ یک بار کاهش موجودی |
| کمبود موجودی باعث شکست نمی‌شود | رفتار دامنه‌ای درست |
| قرارداد عمومی قیمت/موجودی می‌دهد | `ICatalogApi` |
| **لایه‌ی مبدل ترجمه می‌کند** | `decimal` → `Money`، `string` → `Sku` |

---

## ۸. اشتباهات رایج

1. **ارجاع مستقیم به `Product` از سفارش.** یعنی مرز فقط اسمی است؛ با اولین تغییر مدل کاتالوگ می‌شکند.
2. **JOIN بین دو BC در یک DbContext.** مشترک‌کردن دیتابیس بدون قاعده، مرز را نابود می‌کند.
3. **«مدل مشترک» برای کالا در Shared Kernel.** چاق‌ترین دامنه، بدترین دامنه است.
4. **مصرف‌کننده‌ی بدون idempotency.** با At-least-once، دیر یا زود موجودی دو بار کم می‌شود.
5. **کشتن جریان با Exception در کمبود موجودی.** تصمیم کسب‌وکار را به خطای فنی تبدیل می‌کند.
6. **گذاشتن ACL در یکی از دو ماژول.** مرز وابستگی را از یک سمت می‌شکند.

---

## ۹. معماری نهایی

```
                        ┌──────────────────────────────────────┐
   HTTP ───────────────►│ AftabShop.Api  (Minimal API, ISender)│
                        └───────┬──────────────────┬───────────┘
                                │                  │
                  ┌─────────────▼───────┐   ┌──────▼──────────────┐
                  │ Ordering            │   │ Catalog             │
                  │ Domain+Application  │   │ Domain+Application  │
                  │ +Infrastructure     │   │ +Persistence        │
                  └─────────┬───────────┘   └──────▲──────────────┘
                            │  IProductPriceProvider│ IIntegrationEventHandler<OrderPlaced>
                  ┌─────────▼───────────┐          │
                  │ AftabShop.Integration│─────────┘   (ACL)
                  └─────────────────────┘
                  SharedKernel  ← فقط Building Blocks
                  Outbox + In-process Bus  ← حمل رویداد بین دو BC
```
