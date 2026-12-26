# مرحله ۰۴ — ماندگاری با EF Core 10

> **مسیر:** `stages/04-persistence-efcore/`
> **تمرکز:** نگاشت یک مدل دامنه‌ی غنی (با اشیاء ارزشی تغییرناپذیر) به جداول رابطه‌ای، بدون آلوده‌کردن دامنه.

---

## ۱. تصمیم بزرگ این مرحله: چگونه یک مدل تغییرناپذیر را ماندگار کنیم؟

در مرحله‌های قبل، `Money` و `ProductRef` به‌صورت `readonly record struct` بودند: عالی برای دامنه، سخت برای EF.
سه راه پیش رو بود:

| راه | مزیت | هزینه |
|---|---|---|
| **A.** نگاشت به ستون‌های جدا + بازسازی در سازنده‌ی Aggregate | دامنه صددرصد دست‌نخورده | نیاز به سازنده‌ی پارامتری برای هر Aggregate و نگاشت دستی همه‌ی ستون‌ها |
| **B.** تبدیل انواع چندفیلدی به **Owned Type** (کلاس با ست‌تر خصوصی) | نگاشت طبیعی، خوانا، پرس‌وجوپذیر | تغییر `Money`/`ProductRef` از struct به class |
| **C.** ذخیره به‌شکل JSON | ساده | غیرقابل پرس‌وجو، غیرقابل ایندکس |

**انتخاب: B.** و این تغییر در همان مرحله‌ی دامنه هم اعمال شد (کد مرحله ۰۱ تا ۰۳ دست‌نخورده در پوشه‌های خودشان باقی است).
درس مهم: **زیرساخت، بازخورد به دامنه می‌دهد** — اما بازخورد را باید آگاهانه و مستند پذیرفت، نه اینکه دامنه را به ORM بفروشیم.

```csharp
public sealed class Money : ValueObject, IComparable<Money>
{
    private Money() { }                                    // فقط برای EF Core
    private Money(decimal amount, Currency currency) { ... }

    public decimal Amount { get; private set; }             // private set: ORM می‌نویسد، کد دامنه نه
    public Currency Currency { get; private set; } = null!;

    public static Money Create(decimal amount, Currency currency) { ... }
}
```

> نکته: `private set` **ناوردا را نمی‌شکند**، چون تنها نویسنده‌ی آن EF است و EF هنگام بازخوانی همان داده‌ی معتبرِ قبلی را می‌نویسد.

---

## ۲. استراتژی نگاشت: مبدل، نوع تحت مالکیت، یا نادیده‌گرفتن

| نوع در دامنه | ابزار نگاشت | ستون‌ها |
|---|---|---|
| `OrderId`, `OrderLineId`, `CustomerId` | `HasConversion` (Value Converter) | `Id` (TEXT/GUID) |
| `OrderNumber`, `Sku` | `HasConversion` + `HasMaxLength` | `Number`, `ProductSku` |
| `Currency` | `HasConversion` به کد ISO | `Currency`, `DiscountCurrency`, `UnitPriceCurrency` |
| `Quantity` | `HasConversion` به int | `Quantity` |
| `OrderStatus` | `HasConversion<string>()` | `Status` (خوانا در دیتابیس!) |
| `Money` (چندفیلدی) | **OwnsOne** | `DiscountAmount` + `DiscountCurrency` |
| `Address` (چندفیلدی، اختیاری) | **OwnsOne** | `ShipProvince` ... `ShipPhoneNumber` |
| `ProductRef` | **OwnsOne** | `ProductId`, `ProductSku`, `ProductName` |
| `Total`, `PayableTotal`, `TotalItems`, `LineTotal` | **Ignore** (محاسبه‌شده) | — |
| `DomainEvents` | **Ignore** | — |

### چرا `Status` به‌صورت رشته ذخیره می‌شود؟

```csharp
builder.Property(order => order.Status).HasConversion<string>().HasMaxLength(24);
```

اگر عدد ذخیره شود، هر بار کسی ترتیب `enum` را عوض کند، **معنای داده‌های تاریخی عوض می‌شود** (سفارش‌های
`Delivered` به‌صورت ناگهانی `Confirmed` می‌شوند!). رشته، کمی فضای بیشتری می‌گیرد ولی تاریخچه را نجات می‌دهد.

---

## ۳. کد کلیدی: پیکربندی Aggregate

```csharp
builder.Property(order => order.Id)
    .HasConversion(id => id.Value, value => OrderId.From(value))
    .ValueGeneratedNever();

builder.OwnsOne(order => order.Discount, money =>
{
    money.Property(m => m.Amount).HasColumnName("DiscountAmount").IsRequired();
    money.Property(m => m.Currency)
        .HasColumnName("DiscountCurrency")
        .HasConversion(currency => currency.Code, code => Currency.FromCode(code))
        .HasMaxLength(3).IsRequired();
});

builder.HasMany(order => order.Lines)
    .WithOne()
    .HasForeignKey("OrderId")
    .IsRequired()
    .OnDelete(DeleteBehavior.Cascade);

builder.Navigation(order => order.Lines)
    .UsePropertyAccessMode(PropertyAccessMode.Field)
    .HasField("_lines");
```

سه نکته‌ی ظریف:

1. **`OwnsOne` یعنی Table Splitting**: ستون‌های `Money` در همان جدول `Orders` قرار می‌گیرند؛ نه جدول اضافه، نه JOIN.
2. **`PropertyAccessMode.Field`**: ناوبری `Lines` فقط خواندنی است (`IReadOnlyList<OrderLine>`)، پس EF باید
   از فیلد `_lines` استفاده کند؛ وگرنه نمی‌تواند آیتم اضافه کند.
3. **`ValueGeneratedNever`**: شناسه را دامنه تولید می‌کند (`Guid.CreateVersion7()`)، نه دیتابیس. این یک تصمیم DDD است:
   هویت موجودیت باید پیش از ذخیره معلوم باشد تا بتوان رویدادها را با شناسه‌ی درست منتشر کرد.

### دام پنهان: سازنده‌ی پارامتری

خطای واقعی که در این مرحله رخ داد:

```
No suitable constructor was found for the type 'OrderLine'.
Cannot bind 'product', 'unitPrice' in 'OrderLine(OrderLineId id, ProductRef product, Money unitPrice, Quantity quantity)'
Note that only mapped properties can be bound to constructor parameters. Navigations to related entities,
including references to owned types, cannot be bound.
```

دلیل: `OrderLine` سازنده‌ی بدون پارامتر نداشت، پس EF تلاش کرد سازنده‌ی پارامتری را bind کند؛
اما `Product` و `UnitPrice` **نوع تحت مالکیت** هستند و bind نمی‌شوند. راه‌حل:

```csharp
private OrderLine() : base(default) { }   // سازنده‌ی خالی برای ORM
```

**همین یک خط، تفاوت بین «مدل کار می‌کند» و «مدل کار نمی‌کند» است** — و دقیقاً چیزی است که فقط یک تست یکپارچه می‌گیرد.

### دام پنهان دوم: `DateTimeOffset` در SQLite

```
SQLite does not support expressions of type 'DateTimeOffset' in ORDER BY clauses.
```

راه‌حل استاندارد: تبدیل به Ticks (عدد صحیح ۶۴ بیتی):

```csharp
builder.Property(order => order.CreatedAt)
    .HasConversion(value => value.UtcTicks, ticks => new DateTimeOffset(ticks, TimeSpan.Zero))
    .IsRequired();
```

این یک باگ «کلاسیک» است که تا اولین `OrderByDescending` در گزارش سفارش‌ها کسی متوجهش نمی‌شود.

---

## ۴. Unit of Work: ترتیب کارها و یک نقص آگاهانه

```csharp
public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
{
    var aggregates = dbContext.ChangeTracker.Entries<IHasDomainEvents>()
        .Select(entry => entry.Entity)
        .Where(aggregate => aggregate.DomainEvents.Count > 0)
        .ToList();

    var domainEvents = aggregates.SelectMany(a => a.DomainEvents).ToList();

    var affectedRows = await dbContext.SaveChangesAsync(cancellationToken);   // تراکنش ضمنی

    foreach (var aggregate in aggregates) aggregate.ClearDomainEvents();

    if (domainEvents.Count > 0)
    {
        try { await domainEventPublisher.PublishAsync(domainEvents, cancellationToken); }
        catch (Exception exception) { logger.LogError(...); }   // ← نقص آگاهانه
    }

    return affectedRows;
}
```

| مرحله | چرا این ترتیب |
|---|---|
| جمع‌آوری رویدادها **قبل** از SaveChanges | بعد از Save، دامنه رویدادها را پاک می‌کند |
| SaveChanges سپس انتشار | رویداد نباید برای تغییری منتشر شود که در دیتابیس نیفتاده |
| پاک‌سازی بعد از Save | اگر Save شکست بخورد، رویدادها برای تلاش مجدد باقی می‌مانند |

**نقص آگاهانه:** اگر بین `SaveChanges` و `PublishAsync` پروسه از کار بیفتد، تغییر ذخیره شده ولی رویداد از دست می‌رود.
راه‌حل استاندارد **Outbox** است → مرحله ۰۷. تا آن‌جا این را نه پنهان می‌کنیم، نه انکار: لاگ می‌کنیم و در مستند ثبت می‌کنیم.

---

## ۵. شماره‌ی سفارش: UPSERT اتمیک

```csharp
private const string UpsertCommand = """
    INSERT INTO OrderNumberSequences (Date, LastNumber)
    VALUES ($date, 1)
    ON CONFLICT(Date) DO UPDATE SET LastNumber = LastNumber + 1
    RETURNING LastNumber;
    """;
```

الگوی غلطی که بسیاری مرتکب می‌شوند:

```csharp
var last = await db.Sequences.FindAsync(date);           // خواندن
var next = (last?.LastNumber ?? 0) + 1;                   // محاسبه
db.Sequences.Update(...); await db.SaveChangesAsync();    // نوشتن
// ❌ دو درخواست هم‌زمان ⇒ دو سفارش با شماره‌ی یکسان
```

`INSERT ... ON CONFLICT DO UPDATE ... RETURNING` یک دستور اتمیک است. تست:

```
ORD-20261226-0001 → ORD-20261226-0002 → ORD-20261226-0003 → (روز بعد) ORD-20261227-0001
```

---

## ۶. مهاجرت‌ها (Migrations)

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate -p src/AftabShop.Infrastructure -s src/AftabShop.Infrastructure
```

خروجی در `Persistence/Migrations/` و برای ابزار، کلاس `AftabShopDbContextFactory` (Design-Time) لازم است.

تست محافظ:

```csharp
[Fact]
public async Task مهاجرت_ها_روی_پایگاه_داده_اعمال_می_شوند()
{
    await context.Database.MigrateAsync();
    Assert.NotEmpty(await context.Database.GetAppliedMigrationsAsync());
}
```

اگر کسی مدل را تغییر دهد و مهاجرت را فراموش کند، این تست در CI می‌شکند — ارزان‌ترین بیمه‌ی تاریخچه‌ی دیتابیس.

---

## ۷. تست‌های نگاشت (۷ تست)

```csharp
internal sealed class SqliteTestContext : IDisposable
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");   // اتصال باز = دیتابیس زنده

    public SqliteTestContext()
    {
        _connection.Open();
        using var context = NewContext();
        context.Database.EnsureCreated();
    }

    public AftabShopDbContext NewContext() => new(options => options.UseSqlite(_connection));
}
```

| تست | چه چیزی را می‌گیرد |
|---|---|
| ذخیره/بازخوانی کامل | درستی نگاشت همه‌ی اشیاء ارزشی و انواع تحت مالکیت |
| تغییر مقدار قلم | تشخیص تغییرات EF روی ناوبری فیلد-محور |
| انتشار رویدادها | ترتیب «جمع‌آوری → Save → انتشار → پاک‌سازی» |
| شماره‌گذاری روزانه | اتمیک‌بودن UPSERT و ریست روزانه |
| فهرست مشتری / ExistsByNumber | کوئری‌های Repository (و ترتیب‌دهی DateTimeOffset) |
| قیمت کالا | تشخیص واحد پول ناهمسان |
| اعمال مهاجرت | هم‌خوانی مدل و Migration |

**چرا SQLite و نه Mock؟** Mock نمی‌تواند ثابت کند `OwnsOne` درست پیکربندی شده، یا `Include` اقلام را می‌آورد.
قیمت این تست‌ها ۲ ثانیه است؛ ارزشش: کل نگاشت.

---

## ۸. اشتباهات رایج

1. **گذاشتن منطق دامنه در `SaveChanges` override در DbContext** — دامنه باید مستقل بماند؛ این کار آن را به EF گره می‌زند.
2. **`IQueryable` در پورت Repository** — مدل دامنه را به مدل دیتابیس تبدیل می‌کند.
3. **ذخیره‌ی `Total` به‌عنوان ستون** — منبع ناسازگاری. محاسبه‌شده بماند.
4. **`enum` عددی برای وضعیت‌های تاریخی** — شکستن معنای داده با هر تغییر ترتیب.
5. **`HasData` برای داده‌ی آزمایشی بزرگ** — مهاجرت‌های سنگین و غیرقابل‌تغییر؛ داده‌ی نمونه را در Seeder بگذارید.
6. **فراموش‌کردن `AsNoTracking` در مسیرهای خواندن** — مصرف حافظه و کندی در گزارش‌ها (مرحله ۰۶ حل می‌شود).

---

## ۹. پل به مرحله‌ی بعد

اکنون زیرساخت کامل است؛ اما راهی برای فراخوانی موارد استفاده وجود ندارد.
مرحله ۰۵ یک **API واقعی با Minimal API در .NET 10** می‌سازد: نگاشت `Result`/`Error` به HTTP، `ProblemDetails`،
`OpenAPI` توکار و نگاشت خطاهای دامنه به کدهای وضعیت درست.
