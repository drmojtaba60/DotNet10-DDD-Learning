# مرحله ۰۵ — API با Minimal API در .NET 10

> **مسیر:** `stages/05-web-api/`
> **تمرکز:** یک لبه‌ی نازک و صادق: HTTP را به موارد استفاده وصل کن، بدون آنکه دامنه چیزی از HTTP بداند.

---

## ۱. معیار موفقیت این لایه

> **اگر کل لایه‌ی API را حذف کنیم و یک CLI بنویسیم، باید همان رفتار را بگیریم.**

در این مرحله هیچ قاعده‌ی کسب‌وکاری به API اضافه نشد؛ فقط ترجمه: بدنه‌ی JSON → Command، و `Result` → پاسخ HTTP.

```
POST /api/orders/{id}/lines
        │  AddOrderLineRequest
        ▼
   AddOrderLineCommand  ──► Handler ──► Domain ──► Unit of Work
        ▲                                            │
        └────────── Result<AddOrderLineResult> ◄─────┘
                          │
                          ▼
              HTTP 200 / 400 / 404 / 409 (ProblemDetails)
```

---

## ۲. ساختار

```
src/AftabShop.Api/
├── Program.cs                     ← ریشه‌ی ترکیب + خط لوله (۱۲۸ خط با کامنت)
├── Contracts/OrderContracts.cs    ← قراردادهای ورودی (Request DTO)
├── Endpoints/
│   ├── IEndpoint.cs               ← قرارداد ثبت خودکار پایانه
│   ├── OrderEndpoints.cs          ← ۱۱ پایانه‌ی سفارش
│   └── CatalogEndpoints.cs        ← فهرست کالاها (برای تست دستی)
├── Http/
│   ├── ResultHttpExtensions.cs    ← Result → HTTP (تنها نقطه‌ی ترجمه)
│   └── DomainExceptionHandler.cs  ← تور نجات آخر (IExceptionHandler)
├── AftabShop.Api.http             ← اسکریپت تست دستی (Rider/VS Code REST Client)
└── appsettings.json               ← رشته‌ی اتصال + درصد تخفیف
```

---

## ۳. نگاشت `Result` به HTTP

```csharp
public static IResult ToProblem(Error error)
{
    var statusCode = error.Type switch
    {
        ErrorType.Validation => StatusCodes.Status400BadRequest,
        ErrorType.NotFound   => StatusCodes.Status404NotFound,
        ErrorType.Conflict   => StatusCodes.Status409Conflict,
        ErrorType.Forbidden  => StatusCodes.Status403Forbidden,
        _                    => StatusCodes.Status500InternalServerError,
    };

    return TypedResults.Problem(
        title: TitleFor(error.Type),
        detail: error.Message,
        statusCode: statusCode,
        extensions: new Dictionary<string, object?> { ["code"] = error.Code });
}
```

پاسخ واقعی (اجراشده و تست‌شده در همین مرحله):

```http
HTTP/1.1 409 Conflict
Content-Type: application/problem+json

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.10",
  "title": "تعارض با وضعیت فعلی",
  "status": 409,
  "detail": "افزودن کالا فقط در سفارش پیش‌نویس ممکن است.",
  "code": "order.status.placed",
  "traceId": "00-570e55d233de36005712b7f669095b2a-39c27a8e216f0ab7-00"
}
```

**چرا `code` جدا از `detail`؟** `detail` ممکن است فردا به «افزودن کالا در سفارش ثبت‌شده مجاز نیست» تغییر کند
(بازنویسی متن). کلاینت باید روی `code` تصمیم بگیرد، نه روی متن فارسی.

> **نکته:** `traceId` را `AddProblemDetails()` به‌طور خودکار تزریق می‌کند. وقتی کاربر می‌گوید «خطا گرفتم»،
> همین `traceId` پل بین گزارش کاربر و لاگ سرور است.

---

## ۴. ثبت خودکار پایانه‌ها

```csharp
foreach (var endpointType in typeof(Program).Assembly.GetTypes()
             .Where(type => typeof(IEndpoint).IsAssignableFrom(type) && type is { IsAbstract: false, IsInterface: false }))
{
    ((IEndpoint)Activator.CreateInstance(endpointType)!).MapEndpoint(app);
}
```

سه خط بدون هیچ پکیجی: افزودن `PaymentEndpoints` فقط یک فایل جدید است، نه تغییر در `Program.cs`.

---

## ۵. آنچه در .NET 10 استفاده شد

| امکان | جای استفاده | چرا |
|---|---|---|
| `AddOpenApi()` / `MapOpenApi()` | `Program.cs` | مستندات OpenAPI بدون Swashbuckle (مسیر `/openapi/v1.json`) |
| `TypedResults` | همه‌ی پایانه‌ها | خروجی تایپ‌شده، قابل تست واحد، قابل استفاده در `Results<Ok<T>, ProblemHttpResult>` |
| `AddProblemDetails()` + `IExceptionHandler` | خط لوله | پاسخ خطای استاندارد RFC 9457 |
| `MapGroup(...).WithTags(...)` | گروه سفارش | ساختار OpenAPI خوانا و بدون تکرار |
| `CreateAsyncScope()` | بذرپاشی اولیه | Overload جدید برای استفاده‌ی `await using` |
| `public partial class Program;` | انتهای `Program.cs` | دسترسی `WebApplicationFactory<Program>` در تست‌های یکپارچه (مرحله ۰۹) |

---

## ۶. خودآزمایی واقعی (خروجی اجرای واقعی)

```bash
curl -X POST http://localhost:5080/api/orders -H 'Content-Type: application/json' \
     -d '{"customerId":"8f0f64a0-...","currencyCode":"IRR"}'
# {"orderId":"01a2b105-dd25-7f90-8915-080fff5f3a45","number":"ORD-20261226-0001"}

curl -X POST .../api/orders/$ID/lines -d '{"productId":"1111...","quantity":2}'
# {"unitPrice":450000,"quantity":2,"total":900000,"discount":90000,"payableTotal":810000}

curl -X POST .../api/orders/$ID/place -d '{...آدرس...}'
# {"orderId":"...","number":"ORD-20261226-0001","status":"Placed","payableTotal":810000}

curl -X POST .../api/orders/$ID/lines -d '{"productId":"1111...","quantity":1}'
# HTTP 409 — code: order.status.placed   ← قانون دامنه، از طریق HTTP
```

سه چیز در همین چهار درخواست اثبات شد: شماره‌گذاری اتمیک، خواندن قیمت از کاتالوگ (نه از کلاینت)،
و انتشار قانون دامنه تا لبه‌ی سیستم بدون تکرار آن.

---

## ۷. چرا `appsettings.json` درصد تخفیف دارد؟

```json
"Pricing": { "DiscountPercent": 10 }
```

```csharp
builder.Services.AddSingleton<IDiscountPolicy>(_ => new PercentageDiscountPolicy(discountPercent));
```

سیاست تخفیف «قابل تنظیم» است، اما **قانون** نیست که در دیتابیس ذخیره شود؛
این مرز را آگاهانه انتخاب می‌کنیم: پارامتر عملیاتی ← تنظیمات، قاعده‌ی دامنه ← کد.

---

## ۸. اشتباهات رایج این لایه

1. **`catch (Exception)` در پایانه و برگرداندن 500 با پیام خالی** — از `IExceptionHandler` استفاده کنید.
2. **قرار دادن DTO در امضای Handler اپلیکیشن** — وابستگی معکوس به لایه‌ی API.
3. **اعتبارسنجی کسب‌وکار در پایانه** («اگر مقدار منفی بود 400 بده») — این کار ناوردا را از دامنه حذف می‌کند.
4. **برگرداندن موجودیت دامنه** — `Order` را سریالایز نکنید؛ DTO بدهید (هم امنیت، هم پایداری قرارداد).
5. **HTTP 200 برای خطا** — با `ProblemDetails` و کد وضعیت درست، کلاینت‌ها ساده‌تر و امن‌تر می‌شوند.
6. **فراموش‌کردن `CancellationToken`** — وقتی کاربر اتصال را قطع می‌کند، کوئری سنگین باید لغو شود.

---

## ۹. پل به مرحله‌ی بعد

API کار می‌کند، اما دو بوی بد دارد:

1. **هر پایانه یک Handler خاص را می‌شناسد** → افزودن «لاگ»، «اعتبارسنجی»، «تراکنش» به هر مسیر، یعنی تکرار.
2. **مسیر خواندن از همان Repository دامنه استفاده می‌کند** → بار سنگین گزارش‌ها روی مدل دامنه.

مرحله ۰۶ با **CQRS، یک Dispatcher سبک و Pipeline Behaviors** هر دو را حل می‌کند.
