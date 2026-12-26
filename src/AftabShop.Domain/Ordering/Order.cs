using AftabShop.Domain.BuildingBlocks;
using AftabShop.Domain.Exceptions;
using AftabShop.Domain.Ordering.Events;
using AftabShop.Domain.Ordering.Rules;
using AftabShop.Domain.Ordering.ValueObjects;

namespace AftabShop.Domain.Ordering;

/// <summary>
/// «سفارش» — ریشه‌ی تجمیع (Aggregate Root) و قلب این Bounded Context.
///
/// قواعد طراحی که در این کلاس رعایت شده‌اند:
/// ۱) تمام فیلدها private set هستند: تغییر فقط از طریق متدهای رفتاری.
/// ۲) هیچ setter عمومی وجود ندارد؛ سازنده خصوصی است و ساخت از مسیر <see cref="Create"/> انجام می‌شود (Factory).
/// ۳) ناورداها (Invariant) در هر لحظه برقرارند: مثلاً «جمع اقلام همیشه برابر Total است» چون Total محاسبه می‌شود.
/// ۴) هر رفتار، رویداد دامنه‌ی مربوط به خود را ثبت می‌کند: کد، خودش تاریخچه‌ی خود را می‌نویسد.
/// ۵) هیچ ارجاعی به دیتابیس، HTTP، زمان سیستم یا سرویس بیرونی وجود ندارد.
///    حتی «زمان» به‌عنوان پارامتر وارد می‌شود تا Aggregate قابل تست و بی‌طرف بماند (Deterministic).
/// </summary>
public sealed class Order : AggregateRoot<OrderId>
{
    /// <summary>سقف تعداد اقلام سفارش؛ یک قانون کسب‌وکار که درون Aggregate تضمین می‌شود.</summary>
    public const int MaxLines = 50;

    private readonly List<OrderLine> _lines = [];

    /// <summary>سازنده‌ی خالی موردنیاز ORM؛ private است تا هیچ‌کس از بیرون نتواند Aggregate بی‌قاعده بسازد.</summary>
    private Order() : base(default) => Discount = Money.Zero(Currency.IRR);

    private Order(OrderId id, OrderNumber number, CustomerId customerId, Currency currency, DateTimeOffset createdAt)
        : base(id)
    {
        Number = number;
        CustomerId = customerId;
        Currency = currency;
        Status = OrderStatus.Draft;
        CreatedAt = createdAt;
        Discount = Money.Zero(currency);
    }

    /// <summary>شماره‌ی قابل‌خوان سفارش.</summary>
    public OrderNumber Number { get; private set; }

    /// <summary>مالک سفارش (ارجاع به Aggregate مشتری در BC دیگر).</summary>
    public CustomerId CustomerId { get; private set; }

    /// <summary>واحد پول سفارش؛ پس از ساخت تغییر نمی‌کند تا جمع مبالغ همیشه معنا داشته باشد.</summary>
    public Currency Currency { get; private set; } = null!; // ORM ابتدا وهله‌ی خالی می‌سازد و سپس مقداردهی می‌کند

    public OrderStatus Status { get; private set; }

    /// <summary>آدرس تحویل؛ تا زمان ثبت سفارش می‌تواند خالی باشد.</summary>
    public Address? ShippingAddress { get; private set; }

    public string? CancellationReason { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? PlacedAt { get; private set; }

    /// <summary>
    /// تخفیف اعمال‌شده روی سفارش. چرا «مبلغ» و نه «درصد»؟
    /// چون درصد یک «ورودی محاسبه» است و مبلغ، «نتیجه‌ی نهایی»؛ ذخیره‌ی نتیجه باعث می‌شود
    /// تغییر بعدی سیاست‌های تخفیف، سفارش‌های ثبت‌شده‌ی گذشته را دستکاری نکند.
    /// </summary>
    public Money Discount { get; private set; }

    /// <summary>اقلام سفارش فقط خواندنی؛ کسی نمی‌تواند از بیرون به لیست اضافه/حذف کند.</summary>
    public IReadOnlyList<OrderLine> Lines => _lines;

    /// <summary>مبلغ کل — «محاسبه‌شده» و نه «ذخیره‌شده»؛ این تضمین می‌کند هیچ‌گاه با اقلام ناسازگار نشود.</summary>
    public Money Total => _lines.Count == 0
        ? Money.Zero(Currency)
        : _lines.Select(line => line.LineTotal).Aggregate((left, right) => left + right);

    /// <summary>مبلغ قابل پرداخت = جمع اقلام − تخفیف. همیشه نامنفی است چون تخفیف اعتبارسنجی می‌شود.</summary>
    public Money PayableTotal => Total - Discount;

    /// <summary>تعداد کل اقلام (تعداد فیزیکی کالاها، نه تعداد سطرها).</summary>
    public int TotalItems => _lines.Sum(line => line.Quantity.Value);

    /// <summary>
    /// کارخانه‌ی ساخت سفارش. تنها راه ایجاد سفارش معتبر.
    /// شماره و زمان از بیرون تزریق می‌شوند تا Aggregate وابسته به ساعت سیستم یا Sequence دیتابیس نباشد.
    /// </summary>
    public static Order Create(CustomerId customerId, Currency currency, OrderNumber number, DateTimeOffset now)
    {
        var order = new Order(OrderId.New(), number, customerId, currency, now);
        order.Raise(new OrderCreatedDomainEvent(order.Id, customerId, number, now));
        return order;
    }

    /// <summary>ثبت آدرس تحویل؛ فقط تا پیش از نهایی‌شدن سفارش مجاز است.</summary>
    public void SetShippingAddress(Address address)
    {
        Guard.NotNull(address, nameof(address));
        EnsureStatusIs(OrderStatus.Draft, "آدرس تحویل فقط برای سفارش پیش‌نویس قابل تغییر است.");
        ShippingAddress = address;
    }

    /// <summary>
    /// افزودن کالا به سفارش.
    /// دو قانون مهم: ۱) قیمت باید هم‌واحد با سفارش باشد، ۲) اگر کالا از قبل هست، مقدارش افزایش می‌یابد
    /// (به‌جای ساخت سطر تکراری) — این تصمیم دامنه‌ای، جلوی داده‌ی تکراری را می‌گیرد.
    /// </summary>
    public void AddLine(ProductRef product, Money unitPrice, Quantity quantity, DateTimeOffset now)
    {
        EnsureStatusIs(OrderStatus.Draft, "افزودن کالا فقط در سفارش پیش‌نویس ممکن است.");

        if (unitPrice.Currency != Currency)
            throw new BusinessRuleViolationException(
                "order.currency_mismatch",
                $"قیمت کالا باید به {Currency.Symbol} باشد، اما {unitPrice.Currency.Symbol} دریافت شد.");

        var existing = _lines.FirstOrDefault(line => line.Product.ProductId == product.ProductId);
        if (existing is not null)
        {
            existing.IncreaseQuantity(quantity);
            Raise(new OrderLineQuantityChangedDomainEvent(Id, existing.Product, existing.Quantity, now));
            return;
        }

        if (_lines.Count >= MaxLines)
            throw new BusinessRuleViolationException("order.max_lines", $"تعداد اقلام هر سفارش حداکثر {MaxLines} قلم است.");

        var line = OrderLine.Create(product, unitPrice, quantity);
        _lines.Add(line);
        Raise(new OrderLineAddedDomainEvent(Id, product, quantity, now));
    }

    /// <summary>تغییر مقدار یک قلم موجود.</summary>
    public void ChangeLineQuantity(Guid productId, Quantity quantity, DateTimeOffset now)
    {
        EnsureStatusIs(OrderStatus.Draft, "تغییر مقدار فقط در سفارش پیش‌نویس ممکن است.");

        var line = FindLine(productId);
        line.ChangeQuantity(quantity);
        Raise(new OrderLineQuantityChangedDomainEvent(Id, line.Product, quantity, now));
    }

    /// <summary>حذف یک قلم از سفارش.</summary>
    public void RemoveLine(Guid productId, DateTimeOffset now)
    {
        EnsureStatusIs(OrderStatus.Draft, "حذف کالا فقط در سفارش پیش‌نویس ممکن است.");

        var line = FindLine(productId);
        _lines.Remove(line);
        Raise(new OrderLineRemovedDomainEvent(Id, line.Product, now));
    }

    /// <summary>
    /// اعمال تخفیف. Aggregate تضمین می‌کند تخفیف هرگز از جمع اقلام بیشتر نشود،
    /// حتی اگر لایه‌ی بالاتر عدد اشتباهی محاسبه کرده باشد («دفاع در عمق»).
    /// </summary>
    public void ApplyDiscount(Money discount, DateTimeOffset now)
    {
        EnsureStatusIs(OrderStatus.Draft, "تخفیف فقط روی سفارش پیش‌نویس قابل اعمال است.");

        if (discount.Currency != Currency)
            throw new BusinessRuleViolationException(
                "order.currency_mismatch",
                $"تخفیف باید به {Currency.Symbol} باشد، اما {discount.Currency.Symbol} دریافت شد.");

        if (discount > Total)
            throw new BusinessRuleViolationException("order.discount_exceeds_total", "تخفیف نمی‌تواند از مبلغ سفارش بیشتر باشد.");

        if (discount == Discount)
            return; // تغییر واقعی رخ نداده است؛ رویداد تکراری منتشر نمی‌کنیم

        Discount = discount;
        Raise(new OrderDiscountAppliedDomainEvent(Id, discount, PayableTotal, now));
    }

    /// <summary>
    /// نهایی‌کردن سفارش.
    /// تفاوت مهم با مرحله ۰۱: قواعد دیگر «کد if پشت سر هم» نیستند، بلکه مجموعه‌ای از
    /// <see cref="BusinessRule{T}"/>های نام‌دار و قابل ترکیب‌اند. افزودن قانون جدید = افزودن یک کلاس،
    /// بدون تغییر این متد (اصل Open/Closed).
    /// </summary>
    public void Place(DateTimeOffset now)
    {
        foreach (var rule in OrderPlacementRules.All)
            rule.Ensure(this);

        Status = OrderStatus.Placed;
        PlacedAt = now;

        var items = _lines.Select(line => (line.Product.ProductId, line.Quantity.Value)).ToArray();
        Raise(new OrderPlacedDomainEvent(Id, CustomerId, PayableTotal, items, now));
    }

    /// <summary>تأیید سفارش توسط فروشگاه.</summary>
    public void Confirm()
    {
        EnsureStatusIs(OrderStatus.Placed, "تنها سفارش ثبت‌شده قابل تأیید است.");
        Status = OrderStatus.Confirmed;
    }

    /// <summary>ثبت ارسال سفارش.</summary>
    public void Ship()
    {
        EnsureStatusIs(OrderStatus.Confirmed, "تنها سفارش تأییدشده قابل ارسال است.");
        Status = OrderStatus.Shipped;
    }

    /// <summary>ثبت تحویل سفارش.</summary>
    public void Deliver()
    {
        EnsureStatusIs(OrderStatus.Shipped, "تنها سفارش ارسال‌شده قابل تحویل‌شدن است.");
        Status = OrderStatus.Delivered;
    }

    /// <summary>
    /// لغو سفارش با دلیل اجباری. دلیل اجباری است چون «لغو بی‌دلیل» داده‌ی بی‌ارزش تولید می‌کند.
    /// </summary>
    public void Cancel(string reason, DateTimeOffset now)
    {
        if (Status is not (OrderStatus.Draft or OrderStatus.Placed or OrderStatus.Confirmed))
            throw new BusinessRuleViolationException(
                "order.not_cancellable",
                "سفارش پس از ارسال قابل لغو نیست.");

        var normalizedReason = Guard.NotNullOrWhiteSpace(reason, "reason");

        var previousStatus = Status;
        Status = OrderStatus.Cancelled;
        CancellationReason = normalizedReason;

        Raise(new OrderCancelledDomainEvent(Id, normalizedReason, previousStatus, now));
    }

    private OrderLine FindLine(Guid productId)
        => _lines.FirstOrDefault(line => line.Product.ProductId == productId)
           ?? throw new BusinessRuleViolationException("order.line_not_found", "این کالا در سفارش وجود ندارد.");

    /// <summary>نوع‌دهی به خطای «وضعیت نامناسب» تا همه‌ی رفتارها یک پیام یکدست داشته باشند.</summary>
    private void EnsureStatusIs(OrderStatus expected, string message)
    {
        if (Status != expected)
            throw new BusinessRuleViolationException($"order.status.{Status}".ToLowerInvariant(), message);
    }
}
