# مرحله ۰۳ — لایه‌ی اپلیکیشن

> بخشی از دوره‌ی **DDD کدمحور با .NET 10** — پروژه‌ی آفتاب‌شاپ.
> 📘 مستند فنی کامل این مرحله: [`../../docs/03-application-layer.md`](../../docs/03-application-layer.md)
> 🌐 مرجع HTML این مرحله (آفلاین، قابل چاپ): [`../../docs/html/03-application-layer.html`](../../docs/html/03-application-layer.html)

## این مرحله چه اضافه می‌کند؟

پروژه‌ی AftabShop.Application بدون هیچ PackageReference: Result/Error، پورت‌ها (IOrderRepository در دامنه، IUnitOfWork، IProductPriceProvider)، ۱۱ مورد استفاده (Command/Handler) و تست با Fake.

## اجرا

```bash
cd stages/03-application-layer
dotnet test
```

**تست‌ها:** ۴۵ + ۱۳ = ۵۸ تست — همه سبز.

## ساختار

```bash
find . -name "*.cs" -not -path "*/obj/*" -not -path "*/bin/*" | sort
```
