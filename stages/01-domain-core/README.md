# مرحله ۰۱ — هسته‌ی دامنه

> بخشی از دوره‌ی **DDD کدمحور با .NET 10** — پروژه‌ی آفتاب‌شاپ.
> 📘 مستند فنی کامل این مرحله: [`../../docs/01-domain-core.md`](../../docs/01-domain-core.md)
> 🌐 مرجع HTML این مرحله (آفلاین، قابل چاپ): [`../../docs/html/01-domain-core.html`](../../docs/html/01-domain-core.html)

## این مرحله چه اضافه می‌کند؟

ساخت کتابخانه‌ی خالص دامنه: Building Blocks (Entity/AggregateRoot/ValueObject/DomainEvent/Guard)، خطاهای دامنه، اشیاء ارزشی (Money, Currency, Quantity, Sku, Address, OrderNumber, شناسه‌های نوع‌دار)، Aggregate سفارش با گردش وضعیت و ۶ رویداد دامنه.

## اجرا

```bash
cd stages/01-domain-core
dotnet test
```

**تست‌ها:** ۳۰ تست دامنه — همه سبز.

## ساختار

```bash
find . -name "*.cs" -not -path "*/obj/*" -not -path "*/bin/*" | sort
```
