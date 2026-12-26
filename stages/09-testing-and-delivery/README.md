# مرحله ۰۹ — تست و استقرار (پروژه‌ی نهایی)

> بخشی از دوره‌ی **DDD کدمحور با .NET 10** — پروژه‌ی آفتاب‌شاپ.
> 📘 مستند فنی کامل این مرحله: [`../../docs/09-testing-and-delivery.md`](../../docs/09-testing-and-delivery.md)
> 🌐 مرجع HTML این مرحله (آفلاین، قابل چاپ): [`../../docs/html/09-testing-and-delivery.html`](../../docs/html/09-testing-and-delivery.html)

## این مرحله چه اضافه می‌کند؟

تست معماری با Reflection (قانون وابستگی، Aggregateهای sealed، بدون setter عمومی)، تست یکپارچه‌ی API با WebApplicationFactory، Dockerfile، docker-compose و CI.

## اجرا

```bash
cd stages/09-testing-and-delivery
dotnet test
dotnet run --project src/AftabShop.Api
```

**تست‌ها:** ۱۰۵ تست — همه سبز.

## ساختار

```bash
find . -name "*.cs" -not -path "*/obj/*" -not -path "*/bin/*" | sort
```
