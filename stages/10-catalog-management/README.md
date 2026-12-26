# مرحله ۱۰ — مدیریت کاتالوگ و محصولات

> بخشی از دوره‌ی **DDD کدمحور با .NET 10** — پروژه‌ی آفتاب‌شاپ.
> 📘 مستند فنی کامل این مرحله: [`../../docs/10-catalog-management.md`](../../docs/10-catalog-management.md)
> 🌐 مرجع HTML این مرحله (آفلاین، قابل چاپ): [`../../docs/html/10-catalog-management.html`](../../docs/html/10-catalog-management.html)

## این مرحله چه اضافه می‌کند؟

ماژول کاتالوگ تا مرحله ۰۹ فقط **خواندنی** بود: قیمت و موجودی را می‌داد، اما هیچ راهی برای ثبت یا تغییر کالا نداشت.
این مرحله آن شکاف را می‌بندد:

- **سمت نوشتن در دامنه‌ی کاتالوگ:** `IProductRepository`، `ICatalogUnitOfWork`، ناورداهای تازه
  (طول کد کالا، سقف انبار، واحد پول تغییرناپذیر)، رویدادهای `ProductRegistered` و `ProductDeactivated`.
- **فرمان‌های مدیریتی:** ثبت کالا، تغییر قیمت، تغییر عنوان، شارژ انبار، خروج از فروش، بازگشت به فروش —
  هر کدام یک Command با اعتبارسنج، هندلر و کد خطای ماشین‌خوان.
- **پایانه‌های مدیریتی** زیر `/api/admin/products` با **احراز هویت JWT و سیاست نقش `Admin`**
  (خواندن عمومی: `/api/products`)
  (بدون توکن ۴۰۱، با نقش غیرمدیر ۴۰۳).
- **۲۷ تست تازه** (۱۴ → ۳۴ تست کاتالوگ، ۶ → ۱۶ تست API): از دامنه تا مرز امنیتی HTTP.

## اجرا

```bash
cd stages/10-catalog-management
dotnet test
dotnet run --project src/AftabShop.Api
```

**تست‌ها:** ۱۳۵ تست — همه سبز.

## گرفتن توکن مدیر (فقط محیط توسعه)

```bash
curl -X POST http://localhost:5080/api/auth/dev-token \
  -H 'Content-Type: application/json' \
  -H 'X-Dev-Key: aftabshop-dev-key' \
  -d '{"username":"mojtaba","role":"Admin"}'
```

سپس توکن را در هدر بفرستید:

```bash
curl -X POST http://localhost:5080/api/admin/products \
  -H "Authorization: Bearer $TOKEN" -H 'Content-Type: application/json' \
  -d '{"sku":"ABK-2048","title":"کتاب تازه","priceAmount":390000,"currencyCode":"IRR","initialStock":10}'
```

## ساختار

```bash
find . -name "*.cs" -not -path "*/obj/*" -not -path "*/bin/*" | sort
```
