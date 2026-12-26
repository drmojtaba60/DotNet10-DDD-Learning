# مرحله ۰۷ — Outbox و رویداد یکپارچه‌سازی

> بخشی از دوره‌ی **DDD کدمحور با .NET 10** — پروژه‌ی آفتاب‌شاپ.
> 📘 مستند فنی کامل این مرحله: [`../../docs/07-outbox-integration-events.md`](../../docs/07-outbox-integration-events.md)
> 🌐 مرجع HTML این مرحله (آفلاین، قابل چاپ): [`../../docs/html/07-outbox-integration-events.html`](../../docs/html/07-outbox-integration-events.html)

## این مرحله چه اضافه می‌کند؟

تراکنش اتمیک با رویداد (Save → Publish → Save → Commit)، جدول Outbox، رویداد یکپارچه‌سازی OrderPlaced، پردازشگر پس‌زمینه با تلاش مجدد و تست اتمیک‌بودن.

## اجرا

```bash
cd stages/07-outbox-integration-events
dotnet run --project src/AftabShop.Api
```

**تست‌ها:** ۷۰ + ۵ = ۷۵ تست — همه سبز.

## ساختار

```bash
find . -name "*.cs" -not -path "*/obj/*" -not -path "*/bin/*" | sort
```
