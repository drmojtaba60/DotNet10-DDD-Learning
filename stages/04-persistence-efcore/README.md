# مرحله ۰۴ — ماندگاری با EF Core 10

> بخشی از دوره‌ی **DDD کدمحور با .NET 10** — پروژه‌ی آفتاب‌شاپ.
> 📘 مستند فنی کامل این مرحله: [`../../docs/04-persistence-efcore.md`](../../docs/04-persistence-efcore.md)
> 🌐 مرجع HTML این مرحله (آفلاین، قابل چاپ): [`../../docs/html/04-persistence-efcore.html`](../../docs/html/04-persistence-efcore.html)

## این مرحله چه اضافه می‌کند؟

پروژه‌ی Infrastructure: نگاشت Owned Types/Value Converters، Unit of Work با انتشار رویداد، شماره‌گذار اتمیک UPSERT، مهاجرت‌ها و تست‌های نگاشت روی SQLite.

## اجرا

```bash
cd stages/04-persistence-efcore
dotnet test
```

**تست‌ها:** ۵۸ + ۷ = ۶۵ تست — همه سبز.

## ساختار

```bash
find . -name "*.cs" -not -path "*/obj/*" -not -path "*/bin/*" | sort
```
