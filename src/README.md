# نقشه‌ی کد — «چه چیزی کجاست؟»

> گشتن در درخت پوشه‌ها در پروژه‌ای که چند Bounded Context دارد، گم‌کننده است.
> این صفحه فقط یک کار می‌کند: می‌گوید هر مفهوم را کجا پیدا کنید.
>
> **نکته‌ی مهم:** از مرحله ۰۸، «کالا» دیگر در دامنه‌ی سفارش نیست. مدل کالا به ماژول مستقل
> `AftabShop.Catalog` منتقل شد (مهاجرت `RemoveProductsTable`). پس اگر در
> `AftabShop.Domain/Ordering/` دنبال `Product` بگردید، پیدا نمی‌کنید — عمداً همین‌طور است.

---

## ۱. پروژه‌ها در یک نگاه

| پروژه | مسئولیت | مسیر |
|---|---|---|
| `AftabShop.SharedKernel` | بلوک‌های ساختمانی بی‌طرف (Entity, VO, Aggregate, DomainEvent) | [`AftabShop.SharedKernel/`](AftabShop.SharedKernel/) |
| `AftabShop.Domain` | **دامنه‌ی سفارش** (Ordering): `Order`, `OrderLine`, `Money`, قواعد و سیاست‌ها | [`AftabShop.Domain/Ordering/`](AftabShop.Domain/Ordering/) |
| `AftabShop.Application` | use caseهای سفارش، CQRS سبک، پورت‌ها، `Result` | [`AftabShop.Application/`](AftabShop.Application/) |
| `AftabShop.Infrastructure` | EF Core، مخازن سفارش، Outbox، Read Model | [`AftabShop.Infrastructure/`](AftabShop.Infrastructure/) |
| **`AftabShop.Catalog`** | **Bounded Context کاتالوگ**: مدل `Product`، فرمان‌های مدیریت، قرارداد `ICatalogApi` | [`AftabShop.Catalog/`](AftabShop.Catalog/) |
| `AftabShop.Integration` | لایه‌ی مبدل (ACL) بین کاتالوگ و سفارش | [`AftabShop.Integration/`](AftabShop.Integration/) |
| `AftabShop.Api` | Minimal API، احراز هویت JWT، ProblemDetails | [`AftabShop.Api/`](AftabShop.Api/) |

---

## ۲. «کجاست چه چیزی؟»

| می‌خواهید… | بروید به |
|---|---|
| **موجودیت کالا (`Product`)** | [`AftabShop.Catalog/Domain/Product.cs`](AftabShop.Catalog/Domain/Product.cs) |
| شناسه‌ی کالا (`ProductId`) | [`AftabShop.Catalog/Domain/ProductId.cs`](AftabShop.Catalog/Domain/ProductId.cs) |
| قیمت کالا در کاتالوگ (`CatalogPrice`) | [`AftabShop.Catalog/Domain/CatalogPrice.cs`](AftabShop.Catalog/Domain/CatalogPrice.cs) |
| ناورداهای کالا (سقف انبار، یکتایی کد، تغییرناپذیری واحد پول) | همان `Product.cs` — متدهای `ChangePrice`/`Restock`/`Deactivate` |
| رویدادهای کالا | [`AftabShop.Catalog/Domain/Events/`](AftabShop.Catalog/Domain/Events/) |
| مخزن و واحد کار کاتالوگ | [`IProductRepository.cs`](AftabShop.Catalog/Domain/IProductRepository.cs) · [`ICatalogUnitOfWork.cs`](AftabShop.Catalog/Domain/ICatalogUnitOfWork.cs) |
| **فرمان‌های مدیریت محصول** (ثبت، قیمت، عنوان، شارژ، خروج/بازگشت) | [`AftabShop.Catalog/Application/Products/`](AftabShop.Catalog/Application/Products/) |
| اعتبارسنج‌ها و کدهای خطای کاتالوگ | [`ProductValidators.cs`](AftabShop.Catalog/Application/Products/ProductValidators.cs) · [`ProductErrors.cs`](AftabShop.Catalog/Application/Products/ProductErrors.cs) |
| قرارداد عمومی ماژول (`ICatalogApi`) | [`AftabShop.Catalog/Contracts/ICatalogApi.cs`](AftabShop.Catalog/Contracts/ICatalogApi.cs) |
| پایانه‌های **خواندن** کالا (`/api/products`) | [`AftabShop.Api/Endpoints/CatalogEndpoints.cs`](AftabShop.Api/Endpoints/CatalogEndpoints.cs) |
| پایانه‌های **مدیریت** کالا (`/api/admin/products`) | [`AftabShop.Api/Endpoints/ProductAdminEndpoints.cs`](AftabShop.Api/Endpoints/ProductAdminEndpoints.cs) |
| احراز هویت JWT و سیاست `Admin` | [`AftabShop.Api/Auth/`](AftabShop.Api/Auth/) |
| **موجودیت سفارش (`Order`)** | [`AftabShop.Domain/Ordering/Order.cs`](AftabShop.Domain/Ordering/Order.cs) |
| اقلام سفارش (`OrderLine`) | [`AftabShop.Domain/Ordering/OrderLine.cs`](AftabShop.Domain/Ordering/OrderLine.cs) |
| سیاست تخفیف و حداقل مبلغ | [`AftabShop.Domain/Ordering/Policies/`](AftabShop.Domain/Ordering/Policies/) · [`Rules/`](AftabShop.Domain/Ordering/Rules/) |
| ارجاع سفارش به کالا (فقط شناسه، نه موجودیت کامل) | [`AftabShop.Domain/Ordering/ValueObjects/ProductRef.cs`](AftabShop.Domain/Ordering/ValueObjects/ProductRef.cs) |
| use caseهای سفارش | [`AftabShop.Application/Ordering/Orders/`](AftabShop.Application/Ordering/Orders/) |
| Outbox و پردازشگر پس‌زمینه | [`AftabShop.Infrastructure/Outbox/`](AftabShop.Infrastructure/Outbox/) |
| مهاجرت‌های کاتالوگ | [`AftabShop.Catalog/Persistence/Migrations/`](AftabShop.Catalog/Persistence/Migrations/) |

---

## ۳. دو «دام» رایج در گشتن داخل این مخزن

| دام | توضیح |
|---|---|
| «`Product` را در `AftabShop.Domain` پیدا نمی‌کنم» | درست است. از مرحله ۰۸ کاتالوگ یک BC جدا با DbContext جداگانه است؛ مدلش در `AftabShop.Catalog` است. |
| «تاریخ کنار فایل‌ها ۳ ساعت پیش / کامیت مرحله ۰۸ است، پس مرحله ۱۰ پوش نشده» | آن ستون، **آخرین کامیتی است که همان پوشه را تغییر داده**، نه آخرین کامیت مخزن. اگر پوشه‌ای از مرحله ۰۸ به بعد دست نخورده باشد، همان تاریخ می‌ماند. آخرین وضعیت مخزن را در صفحه‌ی اصلی یا [`commits/master`](../../commits/master) ببینید. |

---

## ۴. اجرای پروژه و تست‌ها

```bash
dotnet test                              # ۱۳۵ تست
dotnet run --project src/AftabShop.Api   # http://localhost:5080
```

مستند کامل هر مرحله: `docs/NN-<name>.md` · مرجع HTML آفلاین: `docs/html/NN-<name>.html`
