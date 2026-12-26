# مرحله ۰۷ — Outbox و رویدادهای یکپارچه‌سازی

> **مسیر:** `stages/07-outbox-integration-events/`
> **تمرکز:** از «معمولاً کار می‌کند» به «قابل اعتماد است».

---

## ۱. نقصی که در مرحله ۰۴ اعتراف کردیم

```
SaveChanges  ✔  ──[پروسه کرش می‌کند]──►  Publish  ✘
       تغییر ذخیره شد            رویداد برای همیشه گم شد
```

و مشکل معکوسش (اگر اول منتشر می‌کردیم): رویداد ارسال می‌شد ولی تراکنش Rollback می‌شد →
مصرف‌کننده خبری از سفارشی می‌گرفت که وجود ندارد. **دو نوشتن، یک حقیقت** — این همان چیزی است که Outbox حل می‌کند.

---

## ۲. راه‌حل: یک نوشتن، یک تراکنش، یک صف در همان دیتابیس

```
┌─────────────── تراکنش دیتابیس ───────────────┐
│  UPDATE/INSERT دامنه                          │
│  INSERT INTO OutboxMessages (رویداد یکپارچه)  │
└───────────────────┬──────────────────────────┘
                    │ Commit (هر دو با هم)
                    ▼
        ┌───────────────────────────┐
        │ OutboxProcessor (پس‌زمینه) │──► Message Bus ──► مصرف‌کننده‌ها
        └───────────────────────────┘
```

### واحد کار بازنویسی‌شده

```csharp
await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

var affectedRows = await dbContext.SaveChangesAsync(cancellationToken);      // ۱) تغییرات دامنه
await domainEventPublisher.PublishAsync(domainEvents, cancellationToken);    // ۲) هندلرها پیام Outbox را «اضافه» می‌کنند
await dbContext.SaveChangesAsync(cancellationToken);                         // ۳) ذخیره‌ی Outbox
await transaction.CommitAsync(cancellationToken);                            // ۴) همه یا هیچ
```

سه تصمیم کلیدی:

| تصمیم | دلیل |
|---|---|
| انتشار رویداد **درون** تراکنش | اگر هندلری خطا بدهد، داده‌ی نیمه‌کاره نمی‌ماند |
| `EfOutbox` هیچ `SaveChanges` ای نمی‌زند | اگر می‌زد، از تراکنش جدا می‌شد و اتمیک‌بودن از دست می‌رفت |
| پاک‌کردن `DomainEvents` پس از Commit | در صورت Rollback، رویدادها برای تلاش بعدی باقی می‌مانند |

---

## ۳. از «رویداد دامنه» به «رویداد یکپارچه‌سازی»

```csharp
public sealed class OrderPlacedOutboxHandler(IOutbox outbox) : IDomainEventHandler<OrderPlacedDomainEvent>
{
    public Task HandleAsync(OrderPlacedDomainEvent domainEvent, CancellationToken cancellationToken = default)
        => outbox.EnqueueAsync(new OrderPlacedIntegrationEvent(
            domainEvent.OrderId.Value,
            domainEvent.CustomerId.Value,
            domainEvent.Total.Amount,               // ← decimal، نه Money
            domainEvent.Total.Currency.Code,        // ← string، نه Currency
            domainEvent.Items.Select(i => new OrderItemPayload(i.ProductId, i.Quantity)).ToList(),
            domainEvent.OccurredOn), cancellationToken);
}
```

### چرا این ترجمه لازم است؟

| | رویداد دامنه | رویداد یکپارچه‌سازی |
|---|---|---|
| مالک | تیم دامنه | قرارداد عمومی |
| انواع | `Money`, `Quantity`, `OrderStatus` | `decimal`, `int`, `string` |
| آزادی تغییر | زیاد | کم (SemVer، سازگاری عقب‌رو) |
| زمان انتشار | درون تراکنش | پس از Commit، با Outbox |

اگر `OrderPlacedDomainEvent` را مستقیم منتشر کنیم، هر بازآرایی داخلی دامنه، مصرف‌کننده‌های بیرونی را می‌شکند.

---

## ۴. پردازشگر پس‌زمینه

```csharp
public async Task<int> ProcessPendingAsync(CancellationToken cancellationToken = default)   // عمومی برای تست
{
    await using var scope = scopeFactory.CreateAsyncScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<AftabShopDbContext>();
    var eventBus = scope.ServiceProvider.GetRequiredService<IIntegrationEventBus>();

    var messages = await dbContext.OutboxMessages
        .Where(message => message.ProcessedOn == null && message.Attempts < MaxAttempts)
        .OrderBy(message => message.OccurredOn)
        .Take(BatchSize)
        .ToListAsync(cancellationToken);

    foreach (var message in messages)
    {
        try
        {
            await eventBus.PublishAsync(Deserialize(message), cancellationToken);
            message.ProcessedOn = clock.GetUtcNow();     // ← بعد از انتشار موفق
        }
        catch (Exception exception)
        {
            message.Attempts++;                          // ← تلاش مجدد با سقف
            message.Error = exception.Message[..500];
        }
    }

    await dbContext.SaveChangesAsync(cancellationToken);
    return processed;
}
```

| نکته | چرا این‌طور |
|---|---|
| `BackgroundService` + `PeriodicTimer` | انتشار، پاسخ HTTP را کند نمی‌کند و خطای بروکر، درخواست کاربر را نمی‌شکند |
| ترتیب «انتشار سپس علامت» | اگر بین این دو کرش شود، پیام دوباره ارسال می‌شود (**At-least-once**) |
| `Attempts` + `MaxAttempts` | پیام خراب، بی‌نهایت چرخه را اشغال نمی‌کند (Poison message) |
| ایندکس `(ProcessedOn, OccurredOn)` | کوئری اصلی پردازشگر سریع می‌ماند |
| `IServiceScopeFactory` | سرویس Singleton نمی‌تواند DbContext (Scoped) را مستقیم بگیرد |

---

## ۵. دو باگ واقعی که در همین مرحله رخ داد (و درسش مهم است)

### باگ ۱: `IDomainEventPublisher` به‌صورت Singleton ثبت شده بود

```
System.InvalidOperationException: Cannot resolve scoped service
'IEnumerable<IDomainEventHandler<OrderPlacedDomainEvent>>' from root provider.
```

دلیل: هندلرها Scoped هستند (چون `IOutbox` → `DbContext`)، و یک Singleton نمی‌تواند Scoped بگیرد.
اصلاح: `AddScoped<IDomainEventPublisher, ...>()` و برای پردازشگر، گرفتن گذرگاه از **Scope**.

**درس:** «Singleton سبک است، پس Singleton می‌کنم» یک قاعده‌ی غلط است. هزینه‌ی دیباگ این خطا در تولید،
بسیار بیشتر از صرفه‌جویی یک وهله‌سازی است.

### باگ ۲: شناسه‌ی رویداد پس از Serialize/Deserialize عوض می‌شد

```
Assert.Equal() Failure: Values differ
Expected: 01a2b10a-5dbc-7a5b-b2cf-9cb751000aec
Actual:   01a2b10a-638d-77a6-ae64-454a36329f4a
```

دلیل: `EventId` در سازنده‌ی پایه تولید می‌شد و System.Text.Json آن را در پارامترهای سازنده نداشت ⇒ شناسه‌ی نو.
نتیجه: **کلید idempotency از بین می‌رفت** و پیام تکراری، تکراری تشخیص داده نمی‌شد.

اصلاح:

```csharp
[JsonConstructor]
public OrderPlacedIntegrationEvent(Guid eventId, Guid orderId, ..., DateTimeOffset occurredOn)
    : base(eventId, occurredOn) { ... }
```

**درس:** هر رویدادی که سریالایز می‌شود، باید شناسه‌اش **بازسازی‌پذیر** باشد. این تست، ارزش یک تست یکپارچه را نشان می‌دهد.

---

## ۶. تست‌ها (۵ تست جدید، مجموع ۷۸)

| تست | چه چیزی را تضمین می‌کند |
|---|---|
| `پیام_Outbox_در_همان_تراکنش_ذخیره_می‌شود` | ذخیره‌ی پیام + نوع + محتوا |
| `پردازشگر_پیام_را_منتشر_و_علامت_گذاری_می‌کند` | انتشار و `ProcessedOn` |
| `شکست_انتشار_باعث_تلاش_مجدد_و_ثبت_خطا_می‌شود` | `Attempts`, `Error`, سپس موفقیت |
| `رویداد_پردازش‌شده_دوباره_منتشر_نمی‌شود` | عدم ارسال تکراری |
| `اگر_هندلر_رویداد_دامنه_شکست_بخورد_کل_تراکنش_برمی‌گردد` | **اتمیک‌بودن واقعی** |

آخری مهم‌ترین است:

```csharp
await Assert.ThrowsAsync<InvalidOperationException>(() => unitOfWork.SaveChangesAsync());
Assert.Empty(await readContext.Orders.ToListAsync());     // ← هیچ سفارشی ذخیره نشد
```

---

## ۷. اجرای واقعی (لاگ سرور)

```json
POST /api/orders/{id}/place  →  200
{"orderId":"01a2b10b-...","number":"ORD-20261226-0001","status":"Placed","payableTotal":810000}

info: AftabShop.Infrastructure.Outbox.OutboxProcessor[0]
      پردازشگر Outbox شروع شد.
info: AftabShop.Infrastructure.Outbox.InProcessIntegrationEventBus[0]
      رویداد OrderPlacedIntegrationEvent برای مصرف‌کننده‌ها منتشر شد.
```

---

## ۸. اشتباهات رایج

1. **انتشار مستقیم در `SaveChanges` بدون Outbox.** همان نقص مرحله ۰۴؛ در دمو کار می‌کند، در تولید رویداد گم می‌شود.
2. **`SaveChanges` داخل `IOutbox.EnqueueAsync`.** اتمیک‌بودن را نابود می‌کند.
3. **فرض «Exactly-once».** بروکرها و شبکه، «حداقل یک‌بار» می‌دهند؛ idempotency مسئولیت مصرف‌کننده است.
4. **بدون سقف تلاش.** یک پیام خراب (Poison) می‌تواند صف را قفل کند.
5. **Singleton کردن سرویس‌های وابسته به DbContext.** خطای زمان اجرا، نه کامپایل.
6. **فراموش‌کردن ایندکس روی جدول Outbox.** این جدول سریع رشد می‌کند؛ بدون ایندکس، پردازشگر روی آن می‌خوابد.
7. **نگه‌داشتن پیام‌های پردازش‌شده برای همیشه.** یک Job پاک‌سازی دوره‌ای لازم است (تمرین پیشنهادی).

---

## ۹. پل به مرحله‌ی بعد

اکنون رویدادها با اطمینان منتشر می‌شوند؛ اما **مصرف‌کننده‌ای وجود ندارد**.
مرحله ۰۸ دومین Bounded Context (**کاتالوگ**) را می‌سازد که با مصرف `OrderPlaced` موجودی انبار را رزرو می‌کند —
با رعایت idempotency، مرز ماژول و یک لایه‌ی مبدل (ACL).
