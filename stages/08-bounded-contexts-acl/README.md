# مرحله ۰۸ — مرزهای Bounded Context و ACL

> بخشی از دوره‌ی **DDD کدمحور با .NET 10** — پروژه‌ی آفتاب‌شاپ.
> 📘 مستند فنی کامل این مرحله: [`../../docs/08-bounded-contexts-acl.md`](../../docs/08-bounded-contexts-acl.md)
> 🌐 مرجع HTML این مرحله (آفلاین، قابل چاپ): [`../../docs/html/08-bounded-contexts-acl.html`](../../docs/html/08-bounded-contexts-acl.html)

## این مرحله چه اضافه می‌کند؟

استخراج AftabShop.SharedKernel، ماژول مستقل کاتالوگ (Domain/Contracts/Persistence)، مصرف‌کننده‌ی idempotent رویداد OrderPlaced و لایه‌ی مبدل CatalogProductPriceProvider.

## اجرا

```bash
cd stages/08-bounded-contexts-acl
dotnet run --project src/AftabShop.Api
```

**تست‌ها:** ۷۵ + ۱۴ = ۸۹ تست — همه سبز.

## ساختار

```bash
find . -name "*.cs" -not -path "*/obj/*" -not -path "*/bin/*" | sort
```
