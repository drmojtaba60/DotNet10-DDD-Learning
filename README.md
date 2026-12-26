# دوره‌ی کدمحور DDD با .NET 10 — پروژه‌ی «آفتاب‌شاپ»

> یک دوره‌ی **کامل، مرحله‌به‌مرحله و کدمحور** از Domain-Driven Design در .NET 10.
> هر مرحله یک **پروژه‌ی کامل و قابل اجرا** است که مراحل قبلی را نیز در خود دارد؛
> یعنی می‌توانید هر پوشه را باز کنید، `dotnet test` بزنید و همان نقطه از مسیر را ببینید.

---

## ۱. داستان پروژه

دامنه‌ی نمونه: **«فروشگاه اینترنتی کتاب آفتاب»** — یک فروشگاه آنلاین که در آن:

- **کاتالوگ (Catalog)**: کالاها، کد کالا (SKU)، قیمت و موجودی انبار.
- **سفارش (Ordering)**: سبد خرید، اقلام سفارش، آدرس تحویل، ثبت/تأیید/ارسال/لغو سفارش.

این دامنه انتخاب شد چون هم «قواعد کسب‌وکار واقعی» دارد (واحد پول، حداقل مبلغ، گردش وضعیت، محدودیت مقدار)
و هم به‌قدر کافی بزرگ است که مفاهیم DDD — Aggregate، Bounded Context، رویداد دامنه، Outbox — را در جای واقعی خودشان نشان دهد.

**قرارداد نام‌گذاری:** کد، نام‌ها و ساختار با زبان انگلیسی؛ پیام‌های کاربر، کامنت‌ها و مستندات فارسی.
این همان تفکیک «زبان فراگیر دامنه» از «اصطلاحات فنی» است: `Order`, `OrderLine`, `Money` نام‌های فنیِ مفاهیمی هستند
که در جلسه با متخصص دامنه «سفارش»، «قلم سفارش» و «مبلغ» نامیده می‌شوند.

---

## ۲. پیش‌نیاز

```bash
dotnet --version   # نیاز: .NET SDK 10.x
dotnet test        # اجرای تست‌های هر مرحله
dotnet run --project src/AftabShop.Api   # از مرحله ۰۵ به بعد
```

نسخه‌های استفاده‌شده: **.NET 10** · **C# 14** · **EF Core 10** · **xUnit 2.9** · **ASP.NET Core Minimal APIs**

---

## ۳. نقشه‌ی راه (۱۰ مرحله)

| مرحله | نام مرحله | تمرکز | خروجی قابل لمس |
|---|---|---|---|
| **۰۱** | [`domain-core`](docs/01-domain-core.md) | هسته‌ی دامنه، Building Blocks، Aggregate سفارش | کتابخانه‌ی دامنه + ۳۰ تست واحد، بدون هیچ وابستگی بیرونی |
| **۰۲** | [`rich-domain-model`](docs/02-rich-domain-model.md) | مدل غنی: مشخصه‌ها، سرویس دامنه، سیاست تخفیف، کارخانه | قواعد قیمت‌گذاری و تخفیف درون دامنه |
| **۰۳** | [`application-layer`](docs/03-application-layer.md) | موارد استفاده (Use Case)، پورت‌ها، Result | لایه‌ی اپلیکیشن مستقل از فریم‌ورک |
| **۰۴** | [`persistence-efcore`](docs/04-persistence-efcore.md) | EF Core 10، نگاشت اشیاء ارزشی، Unit of Work، Migration | پایگاه‌داده SQLite + انتشار خودکار رویدادها |
| **۰۵** | [`web-api`](docs/05-web-api.md) | Minimal API در .NET 10، OpenAPI، ProblemDetails | API اجراشدنی با نگاشت خطای دامنه به HTTP |
| **۰۶** | [`cqrs-pipeline`](docs/06-cqrs-pipeline.md) | CQRS، Dispatcher سبک، Pipeline Behaviors، Read Model | جداسازی مسیر نوشتن/خواندن + اعتبارسنجی و لاگ لایه‌ای |
| **۰۷** | [`outbox-integration-events`](docs/07-outbox-integration-events.md) | رویداد دامنه → رویداد یکپارچه‌سازی، Outbox، پردازشگر پس‌زمینه | انتشار قابل‌اعتماد رویدادها (At-least-once) |
| **۰۸** | [`bounded-contexts-acl`](docs/08-bounded-contexts-acl.md) | جداسازی دو Bounded Context، لایه‌ی مبدل (ACL)، ماژولار مونولیت | کاتالوگ و سفارش به‌صورت ماژول‌های مستقل |
| **۰۹** | [`testing-and-delivery`](docs/09-testing-and-delivery.md) | استراتژی تست، تست معماری، Docker، CI | پروژه‌ی نهایی + استقرار |
| **۱۰** | [`catalog-management`](docs/10-catalog-management.md) | مدیریت محصولات (۷ فرمان)، مخزن و واحد کار کاتالوگ، **JWT + سیاست نقش Admin** | کاتالوگ نوشتنی با ۱۰ پایانه (۳ عمومی + ۷ مدیریتی) و مرز امنیتی |

**وضعیت:** همه‌ی ۱۰ مرحله ساخته، اجرا و تست شده‌اند — **۱۳۵ تست، همه سبز** (روی .NET 10.0.405).

> 🔎 **از کجا شروع کنم؟** هر مرحله سه نمای دارد: کد در `stages/NN-<name>/`، مستند متنی در `docs/NN-<name>.md`
> (روی GitHub همین باز می‌شود)، و مرجع HTML آفلاین در `docs/html/NN-<name>.html` (فایل مستقل؛ برای دیدن، دانلود و در مرورگر باز کنید).
> نام هر مرحله در جدول بالا، لینک مستقیم به مستند همان مرحله است.
> 🗺 **نقشه‌ی کد (چه چیزی کجاست؟):** [`src/README.md`](src/README.md) — مثلاً موجودیت کالا در 
> [`src/AftabShop.Catalog/Domain/Product.cs`](src/AftabShop.Catalog/Domain/Product.cs) است، نه در دامنه‌ی سفارش.

هر مرحله در `stages/NN-<name>/` قرار دارد و دو مستند دارد:
`docs/NN-<name>.md` (متنی) و `docs/html/NN-<name>.html` (مرجع HTML مستقل و آفلاین).

> 📦 **مخزن GitHub:** [drmojtaba60/DotNet10-DDD-Learning](https://github.com/drmojtaba60/DotNet10-DDD-Learning)
> — شاخه‌ی `master` · تگ‌های `stage-01`…`stage-10` (هر تگ = یک مرحله‌ی کامل) · ۱۳۵ تست سبز روی کلون تازه.

> 🌐 **مرجع HTML دوره:** [`docs/html/index.html`](docs/html/index.html) — ده سند مستقل + یک صفحه‌ی فهرست.
> هر سند شامل **کلیات، کلیدواژه‌ها، قوانین و قواعد کامل DDD (۲۵ قانون با شناسه)، توضیحات فنی با کد، نقشه‌ی فایل‌ها، چک‌لیست و مراجع** است؛
> بدون CDN و فونت خارجی، تم روشن/تاریک، قابل چاپ و PDF. ساخت مجدد: `python3 docs/html/build.py`.

```
ddd-dotnet10/
├── README.md                        ← همین فایل (نقشه راه)
├── docs/
│   ├── 00-roadmap.md                ← چرا این ترتیب؟ + واژه‌نامه فارسی↔کد
│   ├── 01-domain-core.md            ← مستند فنی غنی هر مرحله (~۲۰۰ خط)
│   ├── ...
│   ├── 09-testing-and-delivery.md
│   └── html/                        ← مرجع HTML آفلاین (index + ۹ سند + build.py)
└── stages/
    ├── 01-domain-core/              ← پروژه‌ی کامل همان مرحله (AftabShop.slnx + README)
    ├── 02-rich-domain-model/
    ├── ...
    ├── 09-testing-and-delivery/     ← تست معماری، Docker و CI
    └── 10-catalog-management/       ← پروژه‌ی نهایی (+ مدیریت محصولات و JWT)
```

### جدول تست‌ها به تفکیک مرحله

| مرحله | ۰۱ | ۰۲ | ۰۳ | ۰۴ | ۰۵ | ۰۶ | ۰۷ | ۰۸ | ۰۹ | ۱۰ |
|---|---|---|---|---|---|---|---|---|---|---|
| تعداد تست | ۳۰ | ۴۵ | ۵۸ | ۶۵ | ۶۵ | ۷۰ | ۷۵ | ۸۹ | ۱۰۵ | **۱۳۵** |

---

## ۴. معماری هدف (مرحله ۱۰)

```
                 ┌──────────────────────────────────────────────┐
   HTTP  ─────►  │  AftabShop.Api  (Minimal APIs, ProblemDetails)│
                 └───────────────┬──────────────────────────────┘
                                 │  Command / Query
                 ┌───────────────▼──────────────────────────────┐
                 │  AftabShop.Application                        │
                 │  Use Cases · Dispatcher · Pipeline · DTO      │
                 │  (فقط به Domain وابسته است)                   │
                 └───────┬───────────────────────────┬──────────┘
                         │ پورت‌ها (Interface)        │
      ┌──────────────────▼─────────┐      ┌──────────▼─────────────┐
      │ AftabShop.Domain           │      │ AftabShop.Infrastructure│
      │ Aggregate · VO · Rules     │◄─────┤ EF Core · Outbox · Bus  │
      │ بدون هیچ وابستگی           │      │ پیاده‌سازی پورت‌ها      │
      └────────────────────────────┘      └────────────────────────┘
```

قانون وابستگی: **Domain → (هیچ)**، **Application → Domain**، **Infrastructure → Application + Domain**، **Api → Application (+ Infrastructure برای Composition Root)**.
این قانون در مرحله ۰۹ با «تست معماری» به‌صورت خودکار تضمین می‌شود؛ و از مرحله ۱۰ نوشتن در ماژول کاتالوگ هم فقط از `ICatalogApi` می‌گذرد.

---

## ۵. چطور از این دوره استفاده کنیم؟

1. از `stages/01-domain-core` شروع کنید و مستند `docs/01-domain-core.md` (یا نسخه‌ی HTML آن: `docs/html/01-domain-core.html`) را بخوانید.
2. تست‌ها را اجرا کنید؛ تست‌ها «مشخصات رفتاری» همان مرحله هستند.
3. قبل از رفتن به مرحله‌ی بعد، `git diff` بین دو پوشه‌ی مرحله را ببینید — دقیقاً همان چیزی است که در دوره «تدریجی» می‌آموزیم:

```bash
diff -ru stages/01-domain-core/src stages/02-rich-domain-model/src
```

4. هر مرحله را می‌توانید مستقل اجرا کنید؛ هیچ مرحله‌ای به مرحله‌ی بعد وابسته نیست.

---

## ۶. آنچه در .NET 10 / C# 14 از آن استفاده شده

| امکان | کجا استفاده شده |
|---|---|
| `Guid.CreateVersion7()` | شناسه‌های زمان‌محور و ایندکس‌پسند در همه‌ی شناسه‌های نوع‌دار |
| `record struct` با سازنده‌ی خصوصی | اشیاء ارزشی مثل `Money`, `Quantity`, `Sku` |
| Collection Expressions (`[]`) | فیلد `_lines` در Aggregate و نگاشت‌ها |
| `Microsoft.AspNetCore.OpenApi` (توکار) | مستندسازی API بدون Swashbuckle |
| `IExceptionHandler` + `ProblemDetails` | نگاشت خطاهای دامنه به پاسخ‌های استاندارد RFC 9457 |
| `TimeProvider` | جایگزین `DateTime.Now` و تست‌پذیری زمان |
| `TypedResults` | پاسخ‌های تایپ‌شده و آزمون‌پذیر در Minimal API |
| `IRequestValidator<>` + Pipeline Behavior | اعتبارسنجی لبه، بدون وابستگی به فریم‌ورک (مرحله ۰۶) |
| `BackgroundService` + `PeriodicTimer` | پردازشگر Outbox (مرحله ۰۷) |
| `AftabShop.slnx` (SLNX) | قالب جدید فایل Solution در .NET 10 |

---

## ۷. اجرای سریع پروژه‌ی نهایی

```bash
cd stages/10-catalog-management

dotnet test                              # ۱۳۵ تست
dotnet run --project src/AftabShop.Api   # http://localhost:5080
# مستندات OpenAPI: http://localhost:5080/openapi/v1.json

# یا با Docker
docker compose up --build
```

سه درخواست برای دیدن کل چرخه (سفارش → رویداد → کاتالوگ):

```bash
curl http://localhost:5080/api/products                                   # شناسه‌ها و موجودی
curl -X POST http://localhost:5080/api/orders -H 'Content-Type: application/json' \
     -d '{"customerId":"8f0f64a0-1111-4a3b-9d3a-2b1c1a1b1c1d","currencyCode":"IRR"}'
# سپس: خط افزودن کالا، ثبت سفارش، و دیدن کاهش موجودی در /api/products/{id}/stock
```

مدیریت محصولات (مرحله ۱۰) زیر `/api/admin/products` است و توکن مدیر می‌خواهد — خواندن عمومی است، نوشتن نه:

```bash
TOKEN=$(curl -s -X POST http://localhost:5080/api/auth/dev-token \
  -H 'Content-Type: application/json' -H 'X-Dev-Key: aftabshop-dev-key' \
  -d '{"username":"mojtaba","role":"Admin"}' | python3 -c 'import json,sys; print(json.load(sys.stdin)["accessToken"])')

curl -X POST http://localhost:5080/api/admin/products -H "Authorization: Bearer $TOKEN" \
  -H 'Content-Type: application/json' \
  -d '{"sku":"ABK-2048","title":"کتاب تازه","priceAmount":390000,"currencyCode":"IRR","initialStock":10}'
```

---

## ۸. نکته‌ی آموزشی: باگ‌های واقعی این دوره

این پروژه «دموی تمیز و بی‌نقص» نیست؛ هر جا باگ واقعی رخ داد، همان‌جا مستند شده است:

| مرحله | باگ | درس |
|---|---|---|
| ۰۴ | `No suitable constructor was found for OrderLine` | نوع تحت مالکیت را نمی‌توان به سازنده bind کرد؛ سازنده‌ی خالی لازم است |
| ۰۴ | `SQLite does not support DateTimeOffset in ORDER BY` | تبدیل به Ticks؛ اولین `OrderByDescending` لو می‌دهد |
| ۰۶ | «هیچ هندلری ثبت نشده» | هندلر باید با «واسط پایه» در DI ثبت شود، نه با نوع کلاس |
| ۰۷ | `Cannot resolve scoped service from root provider` | سرویس دارای وابستگی Scoped، خودش باید Scoped باشد |
| ۰۷ | شناسه‌ی رویداد پس از JSON عوض می‌شد | کلید idempotency باید در `[JsonConstructor]` بازسازی شود |
| ۱۰ | `InvalidOperationException` در `Restock` ⇒ **۵۰۰** | خطای دامنه باید استثنای دامنه باشد تا ۴۰۰/۴۰۹ شود |
| ۱۰ | تست موجودی به ترتیب اجرا وابسته بود | هر تست باید وضعیت خودش را بسازد (restock در ابتدا) |

---

## ۹. مجوز و استفاده

کدها برای یادگیری آزادند. اگر این دوره را در تیم‌تان استفاده می‌کنید، از مرحله ۰۱ شروع کنید و
**قبل از هر مرحله، حدس بزنید مرحله‌ی بعد چه چیزی اضافه می‌کند** — این بهترین تمرین DDD است.
