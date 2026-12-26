# مرحله ۰۶ — CQRS، Dispatcher سبک و Pipeline Behaviors

> **مسیر:** `stages/06-cqrs-pipeline/`
> **تمرکز:** یک ستون فقرات که «رفتارهای عرضی» را از هندلرها بیرون می‌کشد و مسیر خواندن را از مسیر نوشتن جدا می‌کند.

---

## ۱. دو مشکل مرحله ۰۵

**مشکل اول — تکرار رفتارهای عرضی.** برای اینکه هر مورد استفاده لاگ شود یا اعتبارسنجی ورودی داشته باشد،
باید همین کد را در ۱۱ پایانه تکرار کنیم. با ۵۰ پایانه، کسی یادش می‌رود.

**مشکل دوم — مسیر خواندن، Aggregate را بارگذاری می‌کند.** `GetOrderQuery` سفارش را با `Include(Lines)`
می‌خواند تا یک DTO بسازد. برای یک صفحه‌ی نمایش، این کار بیش از حد گران است و مدل دامنه را در معرض
بار ترافیک خواندن قرار می‌دهد.

---

## ۲. ستون فقرات CQRS (بدون MediatR)

```
                 ┌─────────────── ISender ───────────────┐
   HTTP ────────►│  SendAsync(IRequest<TResponse>)        │
                 └───────────────┬───────────────────────┘
                                 │  Reflection: IRequestHandler<TRequest,TResponse>
                 ┌───────────────▼───────────────────────┐
                 │  LoggingBehavior      (بیرونی‌ترین)    │
                 │  └── ValidationBehavior                │
                 │       └── Handler ──► Domain / Ports   │
                 └───────────────────────────────────────┘
```

### قراردادها

```csharp
public interface IRequest<TResponse>;                          // نشانگر
public interface ICommand<TResponse> : IRequest<TResponse>;    // تغییر وضعیت
public interface IQuery<TResponse>   : IRequest<TResponse>;    // فقط خواندن

public interface IRequestHandler<in TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    Task<TResponse> HandleAsync(TRequest request, CancellationToken cancellationToken = default);
}

public interface IPipelineBehavior<in TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    Task<TResponse> HandleAsync(TRequest request, CancellationToken ct, RequestHandlerDelegate<TResponse> next);
}
```

### Dispatcher در ۳۰ خط

```csharp
var handlerType = typeof(IRequestHandler<,>).MakeGenericType(requestType, typeof(TResponse));
var handler = serviceProvider.GetService(handlerType) ?? throw new InvalidOperationException(...);

RequestHandlerDelegate<TResponse> pipeline = () =>
    (Task<TResponse>)handleMethod.Invoke(handler, [request, cancellationToken])!;

// Behaviorها از آخر به اول پیچیده می‌شوند ⇒ اولین Behavior ثبت‌شده، بیرونی‌ترین است
foreach (var behavior in behaviors.AsEnumerable().Reverse())
{
    var next = pipeline;
    pipeline = () => (Task<TResponse>)behaviorMethod.Invoke(behavior, [request, cancellationToken, next])!;
}
```

> **چرا Reflection؟** چون `MakeGenericType` با نوعی که فقط در زمان اجرا معلوم است، در C# ممکن نیست.
> هزینه‌اش ناچیز و اندازه‌گیری‌شده است. اگر روزی گلوگاه شد، راه‌حل کش‌کردن `Type`ها است، نه حذف معماری.

### دو نکته‌ی ریز که در عمل کلی وقت می‌گیرند

1. **ثبت هندلرها با «واسط پایه»**: اگر در DI بنویسید `services.AddScoped<CreateOrderHandler>()`،
   `sender.SendAsync(...)` خطای «هیچ هندلری ثبت نشده» می‌دهد — چون `GetService` دنبال
   `IRequestHandler<CreateOrderCommand, Result<CreateOrderResult>>` می‌گردد. راه درست:

```csharp
foreach (var serviceType in type.GetInterfaces().Where(IsApplicationService))
    builder.Services.AddScoped(serviceType, type);
```

2. **`ResultFactory`**: یک Behavior عمومی نمی‌داند `TResponse` برابر `Result` است یا `Result<T>`.
   یک کلاس کوچک (۲۵ خط، با Reflection در **یک** نقطه) این را حل می‌کند و همان‌جا مستند شده است.

---

## ۳. رفتارها (Behaviors)

```csharp
public sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IRequestValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
{
    public Task<TResponse> HandleAsync(TRequest request, CancellationToken ct, RequestHandlerDelegate<TResponse> next)
    {
        var errors = validators.SelectMany(validator => validator.Validate(request)).ToList();
        return errors.Count == 0 ? next() : Task.FromResult(ResultFactory.Failure<TResponse>(errors[0]));
    }
}
```

| Behavior | کار | هزینه‌ی اضافه‌شده به هندلرها |
|---|---|---|
| `LoggingBehavior` | لاگ نام مورد استفاده + زمان اجرا + خطا | صفر |
| `ValidationBehavior` | اجرای `IRequestValidator<T>` و قطع پردازش در صورت خطا | صفر |
| (مرحله ۰۷) `TransactionBehavior` / Outbox | ذخیره‌ی اتمیک رویدادها | صفر |

### مرز اعتبارسنجی: کجا شکل، کجا قاعده؟

```csharp
// ✅ اعتبارسنج در لایه‌ی اپلیکیشن (شکل داده)
if (request.Quantity is < 1 or > 1_000)
    yield return Error.Validation("quantity.range", "تعداد باید بین ۱ و ۱۰۰۰ باشد.");

// ✅ و دامنه همچنان ناوردای خودش را دارد
Quantity.Create(value)  // ← اگر این‌جا هم رد شود، حتمی است
```

این «دفاع در عمق» است، **نه تکرار بی‌دلیل**: اعتبارسنج، پاسخ سریع و پیام دقیق می‌دهد؛
دامنه، حقیقت نهایی را تضمین می‌کند — حتی اگر کسی فردا از یک CLI یا Worker دیگر دامنه را صدا بزند.

---

## ۴. CQRS در عمل: مسیر خواندن مستقل شد

```csharp
public interface IOrderReadModel
{
    Task<OrderDetailsView?> FindAsync(Guid orderId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrderSummaryView>> ListByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrderSummaryView>> ListRecentAsync(int take, CancellationToken cancellationToken = default);
}
```

پیاده‌سازی `EfOrderReadModel`:

```csharp
var row = await dbContext.Orders
    .AsNoTracking()                                    // ← بدون ردیابی تغییرات
    .Where(order => order.Id == id)
    .Select(order => new OrderDetailsRow
    {
        Id = order.Id,
        Number = order.Number,
        // ...
        ShipCity = order.ShippingAddress != null ? order.ShippingAddress.City : null,
        Lines = order.Lines.Select(line => new OrderLineRow { Product = line.Product, UnitPrice = line.UnitPrice, Quantity = line.Quantity }).ToList(),
    })
    .FirstOrDefaultAsync(cancellationToken);
```

سه درس فنی این‌جا:

1. **هیچ `Include` ای نیست و هیچ Aggregate ای بازسازی نمی‌شود** — فقط داده، در یک کوئری.
2. **پروجکشن دو مرحله‌ای**: `row.Number.Value` و `line.Quantity.Value` در حافظه خوانده می‌شوند،
   چون دسترسی به `.Value` روی اشیاء ارزشیِ دارای `ValueConverter` به SQL ترجمه **نمی‌شود**.
   تلاش برای نوشتن `Select(o => o.Number.Value)` در زمان اجرا با خطای ترجمه شکست می‌خورد.
3. **`AsNoTracking`** در مسیر خواندن: نه Snapshot، نه تغییرشناسی — حافظه و CPU کمتر.
4. برای گزارش‌های سنگین (چند میلیون سطر)، مسیر حرفه‌ای بعدی **SQL خام/Dapper/View دیتابیس** است؛
   همان `IOrderReadModel` بدون تغییر در دامنه و اپلیکیشن، با پیاده‌سازی دیگری جایگزین می‌شود.

### خروجی واقعی API (اجراشده در همین مرحله)

```json
// POST /api/orders/{id}/lines  با quantity=0
HTTP/1.1 400 Bad Request
{ "title": "ورودی نامعتبر است", "detail": "تعداد باید بین ۱ و ۱۰۰۰ باشد.", "code": "quantity.range" }

// GET /api/orders/{id}  ← از مسیر خواندن
{ "id": "...", "number": "ORD-20261226-0001", "status": "Draft",
  "total": 900000.0, "discount": 90000.0, "payableTotal": 810000.0,
  "totalItems": 2, "lines": [ ... ] }

// GET /api/orders?take=5
[ { "id": "...", "number": "ORD-20261226-0001", "status": "Draft",
    "payableTotal": 810000.0, "totalItems": 2, "createdAt": "..." } ]
```

---

## ۵. تفکیک Command و Query — در نوع‌ها، نه فقط در ذهن

| | Command | Query |
|---|---|---|
| تغییر وضعیت | دارد | ندارد (هرگز) |
| بارگذاری Aggregate | دارد (از Repository) | ندارد (Read Model) |
| خروجی | شناسه/نتیجه‌ی عملیات | داده‌ی آماده‌ی نمایش |
| تراکنش | دارد | ندارد |
| Behaviorهای فعال | لاگ، اعتبارسنجی، (تراکنش/Outbox) | لاگ |

توجه: **CQRS سبک** است؛ دیتابیس یکی است. جداکردن دیتابیس خواندن/نوشتن (Event Sourcing یا Projection)
یک گام بسیار بزرگ‌تر است و **در این پروژه لازم نیست** — و همین «لازم نیست» یک تصمیم معماری است، نه تنبلی.

---

## ۶. تست‌ها (۱۸ تست اپلیکیشن + ۱۰ تست زیرساخت)

`SenderAndBehaviorTests`:

```csharp
[Fact]
public async Task رفتار_اعتبارسنجی_پیش_از_هندلر_اجرا_می‌شود_و_در_خطا_هندلر_صدا_زده_نمی‌شود()
{
    var handlerInvoked = false;
    // ... ثبت هندلر جعلی + CreateOrderCommandValidator + ValidationBehavior
    var result = await sender.SendAsync(new CreateOrderCommand(Guid.Empty, "IRR"));

    Assert.Equal("customer_id.empty", result.Error.Code);
    Assert.Equal(ErrorType.Validation, result.Error.Type);
    Assert.False(handlerInvoked);     // ← مهم‌ترین خط: هندلر اجرا نشد
}
```

`ReadModelTests` (زیرساخت): ده تست که ترجمه‌ی SQL پروجکشن‌ها را تضمین می‌کنند —
اگر پروجکشن به SQL ترجمه نشود، این تست‌ها می‌شکنند، نه کاربر.

---

## ۷. اشتباهات رایج

1. **MediatR برای هر پروژه.** برای اکثر پروژه‌ها یک Dispatcher ۳۰ خطی کافی است (همان‌که این‌جا ساختیم).
   MediatR زمانی می‌ارزد که به Notificationها، Streaming و Bulk نیاز داشته باشید.
2. **CQRS یعنی دو دیتابیس.** نه. CQRS یعنی **دو مدل** و دو مسیر. جداسازی فیزیکی، گام بعدی و اختیاری است.
3. **Query هایی که Aggregate را تغییر می‌دهند.** «Query» ای که `SaveChanges` می‌زند، دیگر Query نیست.
4. **اعتبارسنجی کسب‌وکار در Behavior.** گردش وضعیت سفارش و حداقل مبلغ، در دامنه می‌ماند.
5. **فراموش‌کردن `AsNoTracking`.** ردیابی در مسیر خواندن، بی‌دلیل گران است.
6. **Behavior برای همه‌چیز.** هر Behavior یک لایه‌ی Indirectness است؛ ۲ تا ۴ رفتار کافی است.

---

## ۸. پل به مرحله‌ی بعد

اکنون رویدادهای دامنه در همان پروسه و پس از Commit منتشر می‌شوند و «اگر پروسه از کار بیفتد، رویداد گم می‌شود»
(همان نقصی که در مرحله ۰۴ اعتراف کردیم). مرحله ۰۷ آن را برای همیشه حل می‌کند: **الگوی Outbox**
به‌همراه رویدادهای یکپارچه‌سازی و یک پردازشگر پس‌زمینه‌ی قابل‌اعتماد.
