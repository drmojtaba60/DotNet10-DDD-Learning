using System.Linq.Expressions;

namespace AftabShop.SharedKernel.BuildingBlocks;

/// <summary>
/// الگوی «مشخصه» (Specification).
/// چرا Specification و نه یک متد ساده؟ چون یک قاعده را به یک «شیء قابل ترکیب، نام‌گذاری و تست» تبدیل می‌کند:
/// <code>
/// var rule = new OrderMustHaveAtLeastOneLine().And(new OrderMustHaveShippingAddress());
/// </code>
/// مزیت دوم: خروجی <see cref="ToExpression"/> یک Expression Tree است، پس همان قاعده در مرحله ۰۴
/// می‌تواند مستقیماً به کوئری SQL ترجمه شود (بدون تکرار منطق در LINQ و در دیتابیس).
/// </summary>
public abstract class Specification<T>
{
    /// <summary>بیان قاعده به شکل Expression تا هم قابل کامپایل باشد و هم قابل ترجمه به SQL.</summary>
    public abstract Expression<Func<T, bool>> ToExpression();

    /// <summary>ارزیابی روی یک نمونه‌ی مشخص (In-Memory).</summary>
    public bool IsSatisfiedBy(T candidate) => ToExpression().Compile()(candidate);

    public Specification<T> And(Specification<T> other) => new AndSpecification<T>(this, other);

    public Specification<T> Or(Specification<T> other) => new OrSpecification<T>(this, other);

    public Specification<T> Not() => new NotSpecification<T>(this);
}

internal sealed class AndSpecification<T>(Specification<T> left, Specification<T> right) : Specification<T>
{
    public override Expression<Func<T, bool>> ToExpression()
        => ExpressionCombiner.Combine(left, right, Expression.AndAlso);
}

internal sealed class OrSpecification<T>(Specification<T> left, Specification<T> right) : Specification<T>
{
    public override Expression<Func<T, bool>> ToExpression()
        => ExpressionCombiner.Combine(left, right, Expression.OrElse);
}

internal sealed class NotSpecification<T>(Specification<T> inner) : Specification<T>
{
    public override Expression<Func<T, bool>> ToExpression()
    {
        var expression = inner.ToExpression();
        var parameter = expression.Parameters[0];
        var body = Expression.Not(expression.Body);

        return Expression.Lambda<Func<T, bool>>(body, parameter);
    }
}

/// <summary>
/// ابزار اتصال دو Expression؛ نکته‌ی ظریف این‌جاست: هر Expression پارامتر خودش را دارد،
/// پس باید پارامتر سمت راست را با پارامتر سمت چپ «یکسان» کنیم، وگرنه Expression معتبر نخواهد بود.
/// (همین دلیل است که نمی‌توانیم ساده بنویسیم <c>left.Body &amp;&amp; right.Body</c>.)
/// </summary>
internal static class ExpressionCombiner
{
    internal static Expression<Func<T, bool>> Combine<T>(
        Specification<T> left,
        Specification<T> right,
        Func<Expression, Expression, BinaryExpression> merge)
    {
        var leftExpression = left.ToExpression();
        var rightExpression = right.ToExpression();

        var parameter = leftExpression.Parameters[0];
        var rightBody = new ParameterReplaceVisitor(rightExpression.Parameters[0], parameter)
            .Visit(rightExpression.Body)!;

        return Expression.Lambda<Func<T, bool>>(
            merge(leftExpression.Body, rightBody),
            parameter);
    }

    private sealed class ParameterReplaceVisitor(ParameterExpression source, ParameterExpression target)
        : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression node)
            => node == source ? target : base.VisitParameter(node);
    }
}
