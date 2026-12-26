# مرحله ۰۲ — مدل غنی دامنه (Rich Domain Model)

> **مسیر:** `stages/02-rich-domain-model/`
> **تمرکز:** از «قواعد if پشت‌سرهم» به «قواعد نام‌دار، قابل ترکیب و قابل تست».

---

## ۱. مشکلی که این مرحله حل می‌کند

در پایان مرحله ۰۱، متد `Place` چنین بود:

```csharp
public void Place(DateTimeOffset now)
{
    EnsureStatusIs(OrderStatus.Draft, "...");
    if (_lines.Count == 0) throw new BusinessRuleViolationException("order.empty", "...");
    if (ShippingAddress is null) throw new BusinessRuleViolationException("order.address_required", "...");
    Status = OrderStatus.Placed;
}
```

سه ضعف جدی دارد:

1. **غیرقابل ترکیب:** نمی‌توانیم بگوییم «قوانین ثبت سفارش VIP» یا «قوانین ثبت سفارش بین‌المللی» = مجموعه‌ی دیگری از قوانین.
2. **غیرقابل استفاده در کوئری:** نمی‌توانیم همان قاعده را در یک `Where` روی دیتابیس به کار ببریم؛ مجبور می‌شویم منطق را دوباره بنویسیم (و دیر یا زود واگرا می‌شود).
3. **جای تخفیف و قیمت‌گذاری خالی است:** این منطق به «سیاست» وابسته است، نه به یک if ثابت.

---

## ۲. الگوی Specification

```csharp
public abstract class Specification<T>
{
    public abstract Expression<Func<T, bool>> ToExpression();
    public bool IsSatisfiedBy(T candidate) => ToExpression().Compile()(candidate);

    public Specification<T> And(Specification<T> other) => new AndSpecification<T>(this, other);
    public Specification<T> Or(Specification<T> other)  => new OrSpecification<T>(this, other);
    public Specification<T> Not()                       => new NotSpecification<T>(this);
}
```

سه نکته‌ی فنی که کمتر دیده می‌شود:

**۱) چرا `Expression` و نه `Func<T,bool>`؟**
چون `Expression` هم قابل کامپایل است (برای ارزیابی در حافظه) و هم قابل ترجمه به SQL (برای EF Core در مرحله ۰۴). با `Func` فقط حالت اول ممکن است.

**۲) چرا نمی‌توانیم بنویسیم `left.Body && right.Body`؟**
هر `Expression` پارامتر خودش را دارد (`order` در سمت چپ، `order` در سمت راست، ولی دو نمونه‌ی متفاوت). اگر پارامترها یکی نشوند، Expression نامعتبر است. راه‌حل، یک `ExpressionVisitor` کوچک است:

```csharp
private sealed class ParameterReplaceVisitor(ParameterExpression source, ParameterExpression target) : ExpressionVisitor
{
    protected override Expression VisitParameter(ParameterExpression node)
        => node == source ? target : base.VisitParameter(node);
}
```

**۳) `IsSatisfiedBy` هر بار `Compile()` می‌کند.** برای قواعد دامنه (چند بار در روز) بی‌مسئله است؛ در مسیرهای داغ باید نتیجه کامپایل کش شود. این را آگاهانه انتخاب کرده‌ایم و در مستند ثبت می‌کنیم — هزینه‌ی صریح بهتر از بهینه‌سازی خاموش است.

---

## ۳. از Specification به BusinessRule

```csharp
public abstract class BusinessRule<T> : Specification<T>
{
    public abstract string RuleName { get; }        // کد ماشین‌خوان: order.min_amount
    public abstract string ViolationMessage { get; } // پیام فارسی برای کاربر
    public void Ensure(T candidate)
    {
        if (!IsSatisfiedBy(candidate))
            throw new BusinessRuleViolationException(RuleName, ViolationMessage);
    }
}
```

اکنون قواعد، **اشیاء درجه‌یک** هستند: `OrderMustBeDraft`, `OrderMustHaveAtLeastOneLine`, `OrderMustHaveShippingAddress`, `OrderMustMeetMinimumAmount`.

```csharp
public static class OrderPlacementRules
{
    public static IReadOnlyList<BusinessRule<Order>> All { get; } =
    [
        new OrderMustBeDraft(),
        new OrderMustHaveAtLeastOneLine(),
        new OrderMustHaveShippingAddress(),
        new OrderMustMeetMinimumAmount(),
    ];
}
```

و `Order.Place` به این تبدیل می‌شود:

```csharp
public void Place(DateTimeOffset now)
{
    foreach (var rule in OrderPlacementRules.All)
        rule.Ensure(this);
    // ...
}
```

**سود مستقیم:** افزودن قانون جدید (مثلاً «سفارش‌های بالای ۱۰۰ میلیون تومان نیاز به تأیید اعتبارسنجی دارند») = افزودن یک کلاس + یک خط در لیست.
هیچ متدی در Aggregate بازنویسی نمی‌شود → **اصل Open/Closed**.

> **هشدار حرفه‌ای:** Specification یک ابزار است، نه دین. اگر یک قاعده فقط در یک نقطه استفاده می‌شود و هرگز ترکیب نمی‌شود، یک متد خصوصی و یک `if` کافی و خواندنی‌تر است. Specification را جایی به‌کار ببرید که **ترکیب، نام‌گذاری یا اشتراک با کوئری** واقعاً نیاز است.

---

## ۴. سرویس دامنه: قیمت‌گذاری و تخفیف

### ۴.۱ چرا تخفیف درون `Order` نیست؟

تخفیف به «سیاست» وابسته است: مناسبتی، پله‌ای، درصدی، مخصوص مشتری VIP. اگر این منطق را داخل `Order` بگذاریم،
Aggregate به تنظیمات بیرونی وابسته می‌شود و هر تغییر سیاست، Aggregate را تغییر می‌دهد.

### ۴.۲ پورت سیاست

```csharp
public readonly record struct DiscountContext(
    Money Subtotal,
    int ItemCount,
    CustomerId CustomerId,
    DateOnly Today);

public interface IDiscountPolicy
{
    string Name { get; }
    Money Calculate(DiscountContext context);
}
```

توجه کنید که `DiscountContext` **خودِ Order را نمی‌گیرد**. اگر به سیاست، Aggregate می‌دادیم، سیاست می‌توانست وضعیت سفارش را دستکاری کند.
«کمترین سطح دسترسی» یک اصل طراحی است، نه سخت‌گیری.

### ۴.۳ پیاده‌سازی‌ها

| سیاست | رفتار | نکته |
|---|---|---|
| `NoDiscountPolicy` | همیشه صفر | الگوی Null Object؛ هیچ‌جا `null` چک نمی‌کنیم |
| `PercentageDiscountPolicy` | درصد + سقف مبلغ | درصد باید ۱..۹۰ باشد، وگرنه `InvariantViolationException` |
| `QuantityTierDiscountPolicy` | «۵ قلم یا بیشتر ⇒ ۷٪» | آستانه، یک قانون کسب‌وکار است |
| `BestOfDiscountPolicies` | بهترین تخفیف بین چند سیاست | الگوی Composite: ترکیب، خودش یک سیاست است |

### ۴.۴ سرویس دامنه

```csharp
public sealed class OrderPricingService(IDiscountPolicy discountPolicy)
{
    public PricingQuote Quote(Order order, DateOnly today)
    {
        var context = new DiscountContext(order.Total, order.TotalItems, order.CustomerId, today);
        var discount = discountPolicy.Calculate(context);
        if (discount > order.Total) discount = order.Total;   // دفاع در عمق
        return new PricingQuote(order.Total, discount, order.Total - discount, discountPolicy.Name);
    }

    public PricingQuote ApplyPricing(Order order, DateOnly today, DateTimeOffset now)
    {
        var quote = Quote(order, today);
        order.ApplyDiscount(quote.Discount, now);            // تغییر فقط از مسیر رفتار Aggregate
        return quote;
    }
}
```

**سه مشخصه‌ی یک سرویس دامنه‌ی درست:**

1. **بی‌حالت** (Stateless) است.
2. عملیاتی را انجام می‌دهد که «مفهومی از دامنه است ولی مال یک موجودیت نیست».
3. برای انجام کارش به I/O نیاز ندارد (اگر داشت، دیگر سرویس دامنه نیست؛ سرویس اپلیکیشن است).

---

## ۵. تخفیف درون Aggregate: مبلغ، نه درصد

```csharp
public Money Discount { get; private set; }
public Money PayableTotal => Total - Discount;

public void ApplyDiscount(Money discount, DateTimeOffset now)
{
    EnsureStatusIs(OrderStatus.Draft, "تخفیف فقط روی سفارش پیش‌نویس قابل اعمال است.");
    if (discount.Currency != Currency) throw new BusinessRuleViolationException("order.currency_mismatch", "...");
    if (discount > Total) throw new BusinessRuleViolationException("order.discount_exceeds_total", "...");
    if (discount == Discount) return;   // تغییر واقعی نیست ⇒ رویداد تکراری منتشر نکن
    Discount = discount;
    Raise(new OrderDiscountAppliedDomainEvent(Id, discount, PayableTotal, now));
}
```

| تصمیم | چرا |
|---|---|
| ذخیره‌ی **مبلغ** تخفیف و نه درصد | اگر فردا سیاست تخفیف عوض شود، سفارش‌های ثبت‌شده‌ی گذشته نباید تغییر کنند |
| `PayableTotal` محاسبه‌شده | مثل `Total`، ناسازگاری ناممکن |
| بررسی `discount > Total` در دامنه | حتی اگر لایه‌ی بالا اشتباه محاسبه کند، داده‌ی نامعتبر ذخیره نمی‌شود |
| `if (discount == Discount) return;` | رویداد برای «تغییر» منتشر می‌شود، نه برای «تکرار همان مقدار» |

و قانون «حداقل مبلغ» اکنون روی **مبلغ قابل پرداخت** سنجیده می‌شود، نه جمع اقلام:

```csharp
public override Expression<Func<Order, bool>> ToExpression()
    => order => order.PayableTotal.Amount >= MinimumOrderAmounts.For(order.Currency).Amount;
```

این جزئیات کوچک، تفاوت بین «قاعده‌ی درست» و «قاعده‌ی تقریباً درست» است: مشتری‌ای که با تخفیف به زیر حداقل مبلغ می‌رسد، نباید سفارش ثبت کند.

---

## ۶. پورت شماره‌ی سفارش

```csharp
public interface IOrderNumberGenerator
{
    OrderNumber Next(DateOnly date);
}
```

تولید شماره‌ی یکتای روزانه (`ORD-20261226-0007`) به شمارنده‌ی دیتابیس نیاز دارد؛ پس **قرارداد در دامنه** می‌ماند و
**پیاده‌سازی در زیرساخت** (مرحله ۰۴) می‌آید. این همان «وارونگی وابستگی» است: دامنه تعیین می‌کند چه می‌خواهد، نه اینکه چگونه.

---

## ۷. تست‌های مرحله (۴۵ تست)

| فایل | چه چیزی را تضمین می‌کند |
|---|---|
| `SpecificationTests` | ترکیب And/Or/Not، خروجی `Expression` قابل استفاده در LINQ، قواعد ثبت سفارش |
| `DiscountPolicyTests` | درصد، سقف، پله، ترکیب بهترین تخفیف، اعتبارسنجی درصد |
| `OrderPricingServiceTests` | محاسبه‌ی مبلغ قابل پرداخت و اعمال آن روی Aggregate |
| `OrderTests` (به‌روزشده) | همان ناورداهای مرحله ۰۱ + قواعد جدید |

نمونه‌ی مهم:

```csharp
[Fact]
public void حداقل_مبلغ_سفارش_بر_مبنای_مبلغ_قابل_پرداخت_سنجیده_می‌شود()
{
    var order = OrderTestData.DraftOrder();
    order.AddLine(OrderTestData.Product(), OrderTestData.Toman(350_000), Quantity.Create(1), OrderTestData.Now);
    Assert.True(new OrderMustMeetMinimumAmount().IsSatisfiedBy(order));

    order.ApplyDiscount(OrderTestData.Toman(100_000), OrderTestData.Now);

    var exception = Assert.Throws<BusinessRuleViolationException>(
        () => new OrderMustMeetMinimumAmount().Ensure(order));
    Assert.Equal("order.min_amount", exception.Rule);
}
```

---

## ۸. اشتباهات رایج

1. **سرویس دامنه‌ای که Repository می‌گیرد.** آن دیگر سرویس اپلیکیشن است. سرویس دامنه نباید I/O داشته باشد.
2. **گذاشتن سیاست تخفیف داخل Aggregate.** Aggregate باید پایدار و مستقل از تنظیمات باشد.
3. **استفاده‌ی بی‌رویه از Specification برای هر `if`.** کد را طولانی و غیرمستقیم می‌کند.
4. **ذخیره‌ی درصد تخفیف.** تاریخچه‌ی سفارش‌ها را خراب می‌کند.
5. **تکرار قاعده در کوئری و دامنه.** با Expression-based Specification، همان شیء در هر دو جا استفاده می‌شود.

---

## ۹. پل به مرحله‌ی بعد

دامنه‌ی ما اکنون غنی است، اما هنوز:

- کسی «موارد استفاده» را اجرا نمی‌کند: `CreateOrder`, `AddLine`, `PlaceOrder`, `CancelOrder`.
- تراکنش، ذخیره‌سازی و انتشار رویداد وجود ندارد.
- API وجود ندارد.

مرحله ۰۳ لایه‌ی اپلیکیشن را می‌سازد؛ **بدون هیچ فریم‌ورک** — فقط Command/Query، Handler، پورت و `Result`.
