# مرحله ۰۱ — هسته‌ی دامنه (Domain Core)

> **مسیر:** `stages/01-domain-core/`
> **تمرکز:** جایی که DDD واقعاً شروع می‌شود: مدل دامنه، نه دیتابیس، نه فریم‌ورک، نه API.

---

## ۱. هدف این مرحله

این مرحله پاسخ یک سؤال است: **«اگر هیچ وب و هیچ دیتابیسی نداشتیم، قواعد کسب‌وکار کجا زندگی می‌کردند؟»**

خروجی مرحله یک **کتابخانه‌ی خالص** است:

```
stages/01-domain-core/
├── AftabShop.sln
├── Directory.Build.props        ← تنظیمات مشترک (net10.0, Nullable, ImplicitUsings)
├── global.json                  ← قفل نسخه‌ی SDK
├── src/AftabShop.Domain/        ← هیچ PackageReference ندارد!
│   ├── BuildingBlocks/          ← Entity, AggregateRoot, ValueObject, DomainEvent, Guard
│   ├── Exceptions/              ← DomainException, InvariantViolation, BusinessRuleViolation
│   └── Ordering/
│       ├── Order.cs             ← Aggregate Root
│       ├── OrderLine.cs         ← Child Entity
│       ├── OrderStatus.cs       ← ماشین حالت
│       ├── ValueObjects/        ← Money, Currency, Quantity, Sku, ProductRef, OrderNumber, Address, ...
│       └── Events/              ← رویدادهای دامنه
└── tests/AftabShop.Domain.Tests/ ← ۳۰ تست واحد، اجرا در ~۲۳۰ میلی‌ثانیه
```

**نشانه‌ی موفقیت این مرحله:** فایل `AftabShop.Domain.csproj` هیچ `PackageReference` ندارد.
اگر دامنه‌ی شما به `Microsoft.EntityFrameworkCore` وابسته است، دیگر دامنه نیست؛ یک لایه‌ی داده است.

---

## ۲. چهار مفهوم پایه‌ای که در این مرحله ساخته می‌شوند

### ۲.۱ موجودیت (Entity)

موجودیت چیزی است که **هویت** دارد:

```csharp
public abstract class Entity<TId> where TId : notnull
{
    protected Entity(TId id) => Id = id;
    public TId Id { get; protected set; }

    public override bool Equals(object? obj)
        => obj is Entity<TId> other && other.GetType() == GetType()
           && EqualityComparer<TId>.Default.Equals(Id, other.Id);
}
```

نکته‌ی مهم: `GetType()` هم مقایسه می‌شود. بدون آن، اگر `Order` و `Customer` هر دو شناسه‌ی یکسان داشتند «برابر» می‌شدند.

### ۲.۲ شیء ارزشی (Value Object)

شیء ارزشی هویت ندارد؛ با **مقدار** شناخته می‌شود. در پروژه دو سبک را می‌بینید:

| سبک | مثال | چرا |
|---|---|---|
| `readonly record struct` + سازنده‌ی خصوصی + `Create` | `Money`, `Quantity`, `Sku`, `ProductRef` | کوچک، تک‌مقداری یا کم‌مقدار؛ برابری مقداری رایگان از record |
| `sealed class : ValueObject` | `Address` | چند فیلد با منطق برابری مشترک در کلاس پایه |

`saze`: در هر دو سبک، **سازنده خصوصی** است و ساخت فقط از `Create` انجام می‌شود. این تنها راه تضمین ناورداها است:

```csharp
public static Money Create(decimal amount, Currency currency)
{
    if (amount < 0) throw new InvariantViolationException("money.negative", "مبلغ نمی‌تواند منفی باشد.");
    var rounded = decimal.Round(amount, currency.DecimalPlaces, MidpointRounding.AwayFromZero);
    if (rounded != amount)
        throw new InvariantViolationException("money.precision", $"مبلغ به {currency.Symbol} حداکثر {currency.DecimalPlaces} رقم اعشار می‌تواند داشته باشد.");
    return new Money(rounded, currency);
}
```

> **چرا این وسواس روی پول؟** چون `Money` تنها جایی در سیستم است که «مبلغ + واحد پول» را می‌شناسد.
> اگر این ناورداها را اینجا نگیریم، باید در ۲۰ نقطه‌ی دیگر (کنترلر، سرویس، گزارش، ایمیل) تکرارشان کنیم.
> DDD می‌گوید: **قاعده را جایی بگذار که نشود دورش زد.**

### ۲.۳ ریشه‌ی تجمیع (Aggregate Root)

```csharp
public abstract class AggregateRoot<TId> : Entity<TId>, IAggregateRoot where TId : notnull
{
    private readonly List<IDomainEvent> _domainEvents = [];
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    protected void Raise(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);
    public void ClearDomainEvents() => _domainEvents.Clear();
}
```

Aggregate = «مرز سازگاری». کلید واژه‌ها:

- `protected void Raise(...)` → فقط **رفتارهای خود Aggregate** می‌توانند رویداد تولید کنند؛ نه لایه‌ی بیرونی.
- `DomainEvents` فقط خواندنی است → کسی نمی‌تواند تاریخچه را دستکاری کند.
- رویدادها **در حافظه** می‌مانند تا لحظه‌ی Commit تراکنش. (در مرحله ۰۴ یاد می‌گیریم چرا این ترتیب حیاتی است.)

### ۲.۴ رویداد دامنه (Domain Event)

```csharp
public abstract record DomainEvent : IDomainEvent
{
    protected DomainEvent(DateTimeOffset occurredOn)
    {
        EventId = Guid.CreateVersion7();
        OccurredOn = occurredOn;
    }
    public Guid EventId { get; }
    public DateTimeOffset OccurredOn { get; }
    public string EventName => GetType().Name;
}
```

سه تصمیم قابل دفاع:

1. `record` → رویداد یک واقعیت گذشتۀ **تغییرناپذیر** است و برابری مقداری می‌خواهد.
2. `EventId` → پایه‌ی idempotency در مرحله ۰۷ (Outbox و مصرف‌کننده‌ها).
3. `OccurredOn` از **بیرون** تزریق می‌شود؛ دامنه به ساعت سیستم وابسته نمی‌شود.

---

## ۳. آناتومی Aggregate سفارش

```
Order (Aggregate Root)
├── Id: OrderId                 (Guid v7)
├── Number: OrderNumber         (ORD-20261226-0001)
├── CustomerId: CustomerId
├── Currency: Currency          ← پس از ساخت تغییر نمی‌کند
├── Status: OrderStatus         ← Draft → Placed → Confirmed → Shipped → Delivered | Cancelled
├── ShippingAddress: Address?   ← تا زمان Place می‌تواند خالی باشد
├── _lines: List<OrderLine>     ← private؛ بیرون فقط IReadOnlyList می‌بیند
├── Total: Money                ← محاسبه‌شده، ذخیره نمی‌شود
└── DomainEvents                ← تاریخچه‌ی تغییرات خودِ Aggregate
```

### ۳.۱ چرا `Total` ذخیره نمی‌شود؟

```csharp
public Money Total => _lines.Count == 0
    ? Money.Zero(Currency)
    : _lines.Select(line => line.LineTotal).Aggregate((a, b) => a + b);
```

اگر `Total` یک ستون دیتابیس بود، هر مسیر کدی که قلمی اضافه می‌کرد باید یادش می‌ماند `Total` را هم به‌روز کند؛
یک روز یکی یادش می‌رفت و «سفارش با مبلغ غلط» به مشتری می‌رسید. **محاسبه‌ی مشتق‌شده یعنی ناسازگاری ناممکن.**

### ۳.۲ قواعد کسب‌وکار متمرکز در رفتارها

| رفتار | قوانینی که تضمین می‌کند | کد خطا |
|---|---|---|
| `AddLine` | فقط Draft · واحد پول یکسان · حداکثر ۵۰ قلم · کالای تکراری → افزایش مقدار | `order.status.draft`, `order.currency_mismatch`, `order.max_lines` |
| `ChangeLineQuantity` | فقط Draft · قلم باید وجود داشته باشد | `order.line_not_found` |
| `Place` | فقط Draft · حداقل یک قلم · آدرس الزامی | `order.empty`, `order.address_required` |
| `Cancel` | فقط Draft/Placed/Confirmed · دلیل اجباری | `order.not_cancellable` |
| `Ship` | فقط Confirmed | `order.status.confirmed` |

این جدول، «مشخصات» دامنه‌ی ماست؛ همان چیزی که در تست‌ها یک‌به‌یک پوشش داده شده است.

### ۳.۳ چرا متدها `DateTimeOffset now` می‌گیرند؟

```csharp
public void Place(DateTimeOffset now)   // ✅ به‌جای DateTimeOffset.UtcNow
```

- تست بدون `Mock` ساعت: کافی است یک ثابت پاس بدهیم.
- Aggregate بی‌طرف می‌ماند (Deterministic).
- در مرحله ۰۳، `IClock`/`TimeProvider` در لایه‌ی اپلیکیشن زمان را تأمین می‌کند.

---

## ۴. خطاها: تفکیک «ناوردا» از «قانون کسب‌وکار»

```
DomainException(code, message)                ← پیام فارسی، کد ماشین‌خوان
├── InvariantViolationException   ← حالت غیرممکن؛ باگی در کد یا ورودی خام
└── BusinessRuleViolationException ← قاعده‌ی دنیای واقعی؛ بخشی از رفتار سیستم
```

مثال تفاوت:

- `Quantity.Create(0)` → **ناوردا**: مقدار صفر هیچ معنایی در دنیای واقعی ندارد → `InvariantViolationException`
- `order.Place()` روی سفارش خالی → **قانون کسب‌وکار**: مشتری می‌تواند سبد خالی را ثبت کند؟ نه؛ این یک قاعده است → `BusinessRuleViolationException`

این تفکیک در مرحله ۰۵ مستقیماً به HTTP ترجمه می‌شود: ناوردا → `400`, قانون کسب‌وکار → `409`, «یافت نشد» → `404`.

---

## ۵. تصمیم‌های طراحی و دلیلشان

| تصمیم | جایگزین رایج | چرا این را انتخاب کردیم |
|---|---|---|
| شناسه‌ی نوع‌دار (`OrderId`) | `Guid` خام | جابه‌جایی آرگومان‌ها در کامپایل گرفته می‌شود |
| `Guid.CreateVersion7()` | `Guid.NewGuid()` | مرتب بر اساس زمان → درج در ایندکس خوشه‌ای بدون Fragmentasion |
| `ProductRef` (عکس فوری) | ارجاع به `Product` | Aggregateها نباید همدیگر را قفل کنند؛ قیمت لحظه‌ی سفارش باید حفظ شود |
| `Currency` به‌صورت مجموعه بسته | string آزاد | واحد پول نامعتبر در سیستم وجود ندارد |
| `_lines` با `IReadOnlyList` | `List<OrderLine> public` | تغییر فقط از مسیر رفتارهای ریشه (تضمین ناوردا) |
| خطا با exception | `bool TryPlace(...)` | قواعد کسب‌وکار «استثنا»ی مسیر عادی‌اند و پیام‌شان اجباری است |
| بدون MediatR / AutoMapper / FluentValidation | نصب پکیج | در مرحله ۰۱ **هیچ وابستگی‌ای** نداریم؛ هر پکیج بعداً توجیه می‌شود |

---

## ۶. تست‌ها (۳۰ تست، همه سبز)

```
tests/AftabShop.Domain.Tests/
├── Builders/OrderTestData.cs   ← داده‌ی آزمون مشترک + زمان ثابت (قطعی‌بودن تست)
├── ValueObjectTests.cs         ← Money, Quantity, Sku, Address
└── OrderTests.cs               ← ناورداها و گردش وضعیت سفارش
```

نمونه:

```csharp
[Fact]
public void افزودن_کالای_تکراری_مقدار_را_جمع_می‌کند_نه_سطر_تکراری()
{
    var order = OrderTestData.DraftOrder();
    var product = OrderTestData.Product();

    order.AddLine(product, OrderTestData.Toman(100_000), Quantity.Create(1), OrderTestData.Now);
    order.AddLine(product, OrderTestData.Toman(100_000), Quantity.Create(3), OrderTestData.Now);

    Assert.Single(order.Lines);
    Assert.Equal(4, order.TotalItems);
}
```

اجرا:

```bash
cd stages/01-domain-core
dotnet test
# Passed! - Failed: 0, Passed: 30, Skipped: 0, Total: 30
```

> **درس مهم:** اگر نوشتن یک تست دامنه سخت است، یعنی مدل شما به بیرون وابسته شده است.
> سرعت ۲۳۰ میلی‌ثانیه‌ای این ۳۰ تست، پاداش «دامنه‌ی خالص» است.

---

## ۷. اشتباهات رایجی که این مرحله از آن‌ها دوری می‌کند

1. **مدل آنمیک (Anemic Model):** کلاس `Order` فقط `get; set;` دارد و همه‌ی منطق در `OrderService`. نتیجه: قواعد در چند سرویس تکرار می‌شوند و کسی نمی‌داند نسخه‌ی درست کدام است.
2. **Aggregate به‌عنوان DTO دیتابیس:** `Order` همان `OrderTable` است. نتیجه: هر تغییر دیتابیس، مدل را می‌شکند.
3. **ارجاع زنده بین Aggregateها:** `OrderLine.Product` از نوع `Product` (Aggregate دیگر). نتیجه: بارگذاری کل گراف، قفل‌های طولانی و مرزهای مبهم.
4. **`DateTime.Now` درون دامنه:** تست‌ها بی‌ثبات می‌شوند و «سفارش‌های فردا» ساخته می‌شود.
5. **اعتبارسنجی قالب در لبه و قاعده در دامنه، بدون هم‌راستایی:** قاعده‌ی «حداقل مبلغ» باید در دامنه باشد، نه در کنترلر. لبه فقط شکل داده را می‌سنجد.

---

## ۸. تمرین‌های پیشنهادی

1. رفتار `ApplyCoupon(string code)` را اضافه کنید؛ ناوردا: کد تخفیف نامعتبر نباید در وضعیت سفارش اثری بگذارد.
2. قاعده‌ی «حداقل مبلغ سفارش ۵۰۰٬۰۰۰ ریال» را با یک `BusinessRuleViolationException` پیاده کنید و برایش تست بنویسید.
3. `OrderNumber` را به‌گونه‌ای تغییر دهید که شماره‌ی روزانه از ۱۰۰ شروع شود (بدون شکستن تست‌های موجود).

---

## ۹. پل به مرحله‌ی بعد

اکنون یک Aggregate داریم که قواعدش را خودش می‌داند. اما هنوز:

- **تخفیف و قیمت‌گذاری** جایی برای زندگی ندارد (چون به چند Aggregate/کالا نگاه می‌کند).
- **`Place`** فقط «یک لیست ثابت از قوانین» است و نمی‌توانیم قانون‌ها را با هم ترکیب کنیم.
- **ساخت سفارش** در تست‌ها دستی است؛ در دنیای واقعی شماره‌ی سفارش یک سرویس دامنه می‌خواهد.

مرحله ۰۲ همین‌ها را حل می‌کند: **مشخصه (Specification)، سرویس دامنه، سیاست تخفیف، کارخانه و مدل غنی‌تر.**
