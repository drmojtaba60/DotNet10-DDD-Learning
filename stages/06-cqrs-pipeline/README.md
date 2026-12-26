# مرحله ۰۶ — CQRS و Pipeline

> بخشی از دوره‌ی **DDD کدمحور با .NET 10** — پروژه‌ی آفتاب‌شاپ.
> 📘 مستند فنی کامل این مرحله: [`../../docs/06-cqrs-pipeline.md`](../../docs/06-cqrs-pipeline.md)
> 🌐 مرجع HTML این مرحله (آفلاین، قابل چاپ): [`../../docs/html/06-cqrs-pipeline.html`](../../docs/html/06-cqrs-pipeline.html)

## این مرحله چه اضافه می‌کند؟

Dispatcher سبک (ISender)، Pipeline Behaviors (لاگ و اعتبارسنجی)، جداسازی کامل مسیر خواندن با IOrderReadModel/EfOrderReadModel و Queryهای سبک.

## اجرا

```bash
cd stages/06-cqrs-pipeline
dotnet run --project src/AftabShop.Api
```

**تست‌ها:** ۶۵ + ۵ = ۷۰ تست — همه سبز.

## ساختار

```bash
find . -name "*.cs" -not -path "*/obj/*" -not -path "*/bin/*" | sort
```
