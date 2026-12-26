using System.Linq.Expressions;
using AftabShop.SharedKernel.BuildingBlocks;
using AftabShop.Domain.Ordering.Policies;

namespace AftabShop.Domain.Ordering.Rules;

/// <summary>قانون: تنها سفارش پیش‌نویس قابل ثبت است.</summary>
public sealed class OrderMustBeDraft : BusinessRule<Order>
{
    public override string RuleName => "order.status.draft";
    public override string ViolationMessage => "تنها سفارش پیش‌نویس قابل ثبت است.";
    public override Expression<Func<Order, bool>> ToExpression() => order => order.Status == OrderStatus.Draft;
}

/// <summary>قانون: سفارش باید دست‌کم یک قلم داشته باشد.</summary>
public sealed class OrderMustHaveAtLeastOneLine : BusinessRule<Order>
{
    public override string RuleName => "order.empty";
    public override string ViolationMessage => "سفارش بدون کالا قابل ثبت نیست.";
    public override Expression<Func<Order, bool>> ToExpression() => order => order.Lines.Count > 0;
}

/// <summary>قانون: آدرس تحویل الزامی است.</summary>
public sealed class OrderMustHaveShippingAddress : BusinessRule<Order>
{
    public override string RuleName => "order.address_required";
    public override string ViolationMessage => "پیش از ثبت سفارش، آدرس تحویل الزامی است.";
    public override Expression<Func<Order, bool>> ToExpression() => order => order.ShippingAddress != null;
}

/// <summary>
/// قانون: مبلغ قابل پرداخت باید دست‌کم برابر «حداقل مبلغ سفارش» آن واحد پول باشد.
/// دقت کنید قاعده روی «مبلغ قابل پرداخت» است، نه جمع اقلام؛ تخفیف هم در آن لحاظ می‌شود.
/// </summary>
public sealed class OrderMustMeetMinimumAmount : BusinessRule<Order>
{
    public override string RuleName => "order.min_amount";

    public override string ViolationMessage
        => "مبلغ سفارش کمتر از حداقل مبلغ مجاز برای ثبت است.";

    public override Expression<Func<Order, bool>> ToExpression()
        => order => order.PayableTotal.Amount >= MinimumOrderAmounts.For(order.Currency).Amount;
}

/// <summary>
/// مجموعه‌ی قوانین «ثبت سفارش».
/// نکته‌ی معماری: ترتیب قوانین، ترتیب اولویت پیام‌ها برای کاربر است؛ اولین قانون نقض‌شده گزارش می‌شود.
/// </summary>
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
