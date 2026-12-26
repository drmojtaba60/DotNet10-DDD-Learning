# مرحله ۰۲ — مدل غنی دامنه

> بخشی از دوره‌ی **DDD کدمحور با .NET 10** — پروژه‌ی آفتاب‌شاپ.
> 📘 مستند فنی کامل این مرحله: [`../../docs/02-rich-domain-model.md`](../../docs/02-rich-domain-model.md)
> 🌐 مرجع HTML این مرحله (آفلاین، قابل چاپ): [`../../docs/html/02-rich-domain-model.html`](../../docs/html/02-rich-domain-model.html)

## این مرحله چه اضافه می‌کند؟

افزودن Specification/BusinessRule، قواعد نام‌دار ثبت سفارش، سیاست‌های تخفیف (درصدی/پله‌ای/ترکیبی)، سرویس دامنه‌ی قیمت‌گذاری و پورت تولید شماره‌ی سفارش.

## اجرا

```bash
cd stages/02-rich-domain-model
dotnet test
```

**تست‌ها:** ۴۵ تست دامنه — همه سبز.

## ساختار

```bash
find . -name "*.cs" -not -path "*/obj/*" -not -path "*/bin/*" | sort
```
