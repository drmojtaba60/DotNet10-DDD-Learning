# مرحله ۰۳ — لایه‌ی اپلیکیشن (Use Cases + Ports)

> **مسیر:** `stages/03-application-layer/`
> **تمرکز:** از «مدل دامنه» به «عملیات کاربر» بدون آلوده‌کردن دامنه.

---

## ۱. جایگاه این لایه

```
HTTP / CLI / Worker
      │
      ▼
Application  ← «چه کاری؟» (هماهنگ‌کردن دامنه، تراکنش، دسترسی به بیرون)
      │
      ▼
Domain       ← «چگونه؟» (قواعد کسب‌وکار)
```

لایه‌ی اپلیکیشن سه کار می‌کند و **نه** یک کار بیشتر:

1. ورودی خام را به اشیاء ارزشی تبدیل می‌کند (`"IRR"` → `Currency`، `"123"` → `Address` با اعتبارسنجی).
2. عملیات دامنه را صدا می‌زند (قواعد کسب‌وکار **اینجا نوشته نمی‌شوند**).
3. مرز تراکنش را می‌بندد (`IUnitOfWork.SaveChangesAsync`).

> **قاعده‌ی طلایی:** اگر در یک Handler عبارت `if` مربوط به کسب‌وکار دیدید، آن `if` جای اشتباهی است — باید به دامنه منتقل شود.

---

## ۲. ساختار پروژه

```
src/AftabShop.Application/
├── Common/
│   ├── Error.cs               ← کد + پیام + نوع (Validation/NotFound/Conflict/...)
│   ├── Result.cs              ← Result و Result<T>
│   └── DomainErrorMapper.cs   ← تنها نقطه‌ی ترجمه‌ی DomainException → Error
├── Abstractions/              ← «پورت»ها (قراردادهایی که دامنه صاحبشان نیست)
│   ├── IUnitOfWork.cs
│   └── IProductPriceProvider.cs
└── Ordering/Orders/           ← یک پوشه برای هر مورد استفاده
    ├── OrderDto.cs            ← مرز قرارداد با بیرون
    ├── OrderErrors.cs         ← کدهای خطای استانداردشده
    ├── CreateOrder/           ← Command + Handler
    ├── AddOrderLine/
    ├── ChangeOrderLineQuantity/
    ├── RemoveOrderLine/
    ├── PlaceOrder/
    ├── CancelOrder/
    ├── Lifecycle/             ← Confirm / Ship / Deliver
    └── Queries/               ← GetOrder / GetCustomerOrders
```

توجه: پروژه‌ی `AftabShop.Application` **هیچ `PackageReference` ندارد**. تنها وابستگی‌اش، `AftabShop.Domain` است.

---

## ۳. Result به‌جای Exception برای شکست‌های قابل‌انتظار

```csharp
public sealed record Error(string Code, string Message, ErrorType Type);

public class Result { public bool IsSuccess { get; } public Error Error { get; } ... }
public sealed class Result<TValue> : Result { public TValue Value { get; } ... }
```

| موقعیت | ابزار درست |
|---|---|
| «سفارش یافت نشد»، «کالا موجود نیست»، «سبد خالی است» | `Result` (شرایط عادی عملیات) |
| «دیتابیس قطع شد»، «null غیرمنتظره»، «باگ» | `Exception` (شرایط استثنایی) |

### ترجمه‌ی خطاهای دامنه

```csharp
public static Error ToError(this DomainException exception) => exception switch
{
    InvariantViolationException => Error.Validation(exception.Code, exception.Message),   // 400
    BusinessRuleViolationException => Error.Conflict(exception.Code, exception.Message),  // 409
    _ => Error.Failure(exception.Code, exception.Message),                                // 500
};
```

و Handlerها به‌جای `try/catch` تکراری، از یک پوشش استفاده می‌کنند:

```csharp
return DomainErrorMapper.TryAsync(async () => { ... return Result.Success(...); });
```

**دقت کنید:** دو overload داریم (`Func<Task<Result>>` و `Func<Task<Result<T>>>`). اگر فقط نسخه‌ی Generic را داشتیم،
`Result<Result<T>>` نتیجه می‌داد — یک اشتباه رایج و گیج‌کننده که در همین دوره اتفاق افتاد و اصلاح شد.

---

## ۴. نمونه‌ی یک مورد استفاده‌ی کامل

```csharp
public sealed record AddOrderLineCommand(Guid OrderId, Guid ProductId, int Quantity);

public sealed class AddOrderLineHandler(
    IOrderRepository repository,
    IProductPriceProvider productPriceProvider,
    IDiscountPolicy discountPolicy,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
{
    public Task<Result<AddOrderLineResult>> HandleAsync(AddOrderLineCommand command, CancellationToken cancellationToken = default)
        => DomainErrorMapper.TryAsync(async () =>
        {
            var order = await repository.FindAsync(OrderId.From(command.OrderId), cancellationToken);
            if (order is null)
                return Result.Failure<AddOrderLineResult>(OrderErrors.NotFound(command.OrderId));

            var price = await productPriceProvider.FindAsync(command.ProductId, order.Currency, cancellationToken);
            if (price is null)
                return Result.Failure<AddOrderLineResult>(OrderErrors.ProductNotFound(command.ProductId));

            var now = clock.GetUtcNow();

            // ۱) تغییر دامنه از مسیر رفتار خودش
            order.AddLine(
                ProductRef.Create(price.ProductId, price.Sku.Value, price.Name),
                price.UnitPrice,
                Quantity.Create(command.Quantity),
                now);

            // ۲) قیمت‌گذاری مجدد کل سفارش با سیاست فعلی تخفیف (سرویس دامنه)
            var quote = new OrderPricingService(discountPolicy)
                .ApplyPricing(order, DateOnly.FromDateTime(now.UtcDateTime), now);

            // ۳) Commit
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(new AddOrderLineResult(...));
        });
}
```

سه نکته‌ی مهم:

1. **قیمت از کلاینت گرفته نمی‌شود.** `AddOrderLineCommand` فقط `ProductId` و `Quantity` دارد. اگر قیمت را از کلاینت می‌گرفتیم، هر کسی می‌توانست کتاب ۴۰۰ هزار تومانی را ۱ تومان بخرد (یک آسیب‌پذیری واقعی و بسیار رایج).
2. **`TimeProvider` تزریق شده است**؛ نه `DateTime.Now`. تست‌ها زمان ثابت دارند.
3. **`CancellationToken` همه‌جا منتقل می‌شود** — در API، در EF، در HTTP به کاتالوگ.

---

## ۵. پورت‌ها: مرزهای سیستم

| پورت | صاحب قرارداد | پیاده‌سازی |
|---|---|---|
| `IOrderRepository` | **Domain** (چون Aggregate مال دامنه است) | `Infrastructure` (مرحله ۰۴) |
| `IOrderNumberGenerator` | **Domain** (سرویس دامنه) | `Infrastructure` |
| `IUnitOfWork` | **Application** (تراکنش، موضوع فنی است) | `Infrastructure` |
| `IProductPriceProvider` | **Application** (نیاز هماهنگی بین BC ها) | ACL کاتالوگ (مرحله ۰۸) |
| `TimeProvider` | BCL (.NET) | تست: `FixedTimeProvider` |

> **قاعده:** قرارداد را در پایین‌ترین لایه‌ای بگذارید که صاحبِ مفهوم است. `IOrderRepository` در دامنه است چون «مجموعه‌ی سفارش‌ها» یک مفهوم دامنه‌ای است. `IUnitOfWork` در اپلیکیشن است چون «تراکنش» یک مفهوم فنی است.

### چرا `IQueryable` برنمی‌گردانیم؟

اگر `IOrderRepository` متدی مثل `IQueryable<Order> Query()` داشت، لایه‌ی بالاتر می‌توانست هر کوئری دلبخواهی بنویسد؛ نتیجه:

- مدل دامنه به مدل دیتابیس گره می‌خورد؛
- تغییر نگاشت‌ها همه‌ی Handlerها را می‌شکند؛
- تست‌کردن Repository بدون دیتابیس ناممکن می‌شود.

به‌جایش متدهای معنادار داریم: `FindAsync`, `ListByCustomerAsync`, `ExistsByNumberAsync`.
**Repository = مجموعه‌ای در سطح Aggregate، نه یک لایه‌ی دسترسی داده.**

---

## ۶. چرا `IOrderNumberGenerator` در این مرحله async شد؟

در مرحله ۰۲ امضا این بود: `OrderNumber Next(DateOnly date)`. پیاده‌سازی واقعی نیاز به شمارنده‌ی روزانه در دیتابیس دارد؛
یک پیاده‌سازی بد این‌گونه می‌شود:

```csharp
public OrderNumber Next(DateOnly date) => _repository.NextSequenceAsync(date).Result;  // ❌ Deadlock / Thread starvation
```

بنابراین **پورت باید قید واقعیت را بپذیرد**:

```csharp
Task<OrderNumber> NextAsync(DateOnly today, CancellationToken cancellationToken = default);
```

این یک درس عمومی است: قراردادها را طوری طراحی کنید که پیاده‌سازی درست، ساده‌ترین پیاده‌سازی باشد.

---

## ۷. تست‌ها (۱۳ تست)

در این مرحله عمداً از **Mock framework** استفاده نکردیم؛ «Fake»های دستی نوشتیم:

```csharp
internal sealed class FakeOrderRepository : IOrderRepository   // ~۲۰ خط
internal sealed class FakeUnitOfWork : IUnitOfWork             // شمارش Save
internal sealed class FakeProductPriceProvider : IProductPriceProvider
internal sealed class FakeOrderNumberGenerator : IOrderNumberGenerator
internal sealed class FixedTimeProvider : TimeProvider
```

نمونه:

```csharp
[Fact]
public async Task افزودن_کالا_قیمت_را_از_کاتالوگ_می‌خواند_و_تخفیف_را_محاسبه_می‌کند()
{
    var orderId = await CreateDraftOrderAsync();
    var result = await AddLineHandler().HandleAsync(new AddOrderLineCommand(orderId, ProductId, 2));

    Assert.Equal(400_000m, result.Value.UnitPrice);
    Assert.Equal(800_000m, result.Value.Total);
    Assert.Equal(80_000m, result.Value.Discount);      // ۱۰٪
    Assert.Equal(720_000m, result.Value.PayableTotal);
}
```

| تست | چه چیزی را تضمین می‌کند |
|---|---|
| ساخت سفارش | یک بار `Add` و یک بار `SaveChanges` |
| واحد پول نامعتبر | `ErrorType.Validation` با کد `currency.unknown` |
| افزودن کالا | خواندن قیمت از کاتالوگ + اعمال تخفیف |
| سفارش/کالای ناموجود | `ErrorType.NotFound` با کدهای استاندارد |
| افزودن کالا به سفارش ثبت‌شده | ترجمه‌ی قانون دامنه به `Conflict` |
| آدرس نامعتبر | `address.postal_code` با نوع Validation |
| گردش کامل Confirmed → Shipped → Delivered | درستی Commandهای چرخه‌ی عمر |
| ارسال سفارش تأییدنشده | تعارض (Conflict) |
| لغو سفارش | ثبت دلیل و وضعیت `Cancelled` |
| تغییر مقدار/حذف قلم | بازمحاسبه‌ی جمع و تخفیف |

---

## ۸. اشتباهات رایج

1. **دستیابی مستقیم Handler به `DbContext`.** آن‌گاه لایه‌ی اپلیکیشن به EF گره می‌خورد و تست آن دیتابیس می‌خواهد.
2. **نوشتن قاعده‌ی کسب‌وکار در Handler** («اگر مقدار بیشتر از ۵ بود رد کن»). قاعده باید در `Quantity.Create` یا در Aggregate باشد.
3. **برگرداندن Aggregate به بیرون.** در API و در قرارداد، DTO بدهید.
4. **قبول قیمت از کلاینت.** همیشه از منبع حقیقت (کاتالوگ/دیتابیس) بخوانید.
5. **`catch (Exception)` عمومی در Handler.** فقط `DomainException` را ترجمه کنید؛ بقیه باید بالا بروند و لاگ شوند.
6. **کشیدن `CancellationToken` از دست.** هر فراخوانی async باید آن را منتقل کند، وگرنه عملیات رهاشده پول و منابع می‌سوزاند.

---

## ۹. پل به مرحله‌ی بعد

اکنون همه‌چیز در حافظه است. مرحله ۰۴:

- **EF Core 10**: نگاشت Aggregate به جدول‌ها، اشیاء ارزشی به ستون‌ها (Owned Types)، شناسه‌های نوع‌دار با Value Converter.
- **Unit of Work واقعی** که رویدادهای دامنه را **پس از Commit** منتشر می‌کند.
- **مهاجرت‌ها** (Migrations) و داده‌ی اولیه.
