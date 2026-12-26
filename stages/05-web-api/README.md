# مرحله ۰۵ — API با Minimal API

> بخشی از دوره‌ی **DDD کدمحور با .NET 10** — پروژه‌ی آفتاب‌شاپ.
> 📘 مستند فنی کامل این مرحله: [`../../docs/05-web-api.md`](../../docs/05-web-api.md)
> 🌐 مرجع HTML این مرحله (آفلاین، قابل چاپ): [`../../docs/html/05-web-api.html`](../../docs/html/05-web-api.html)

## این مرحله چه اضافه می‌کند؟

پروژه‌ی AftabShop.Api: نگاشت Result/Error به ProblemDetails، IExceptionHandler، OpenAPI توکار .NET 10، ثبت خودکار پایانه‌ها، فایل .http برای تست دستی.

## اجرا

```bash
cd stages/05-web-api
dotnet run --project src/AftabShop.Api
```

**تست‌ها:** ۶۵ تست + اجرای واقعی API — همه سبز.

## ساختار

```bash
find . -name "*.cs" -not -path "*/obj/*" -not -path "*/bin/*" | sort
```
