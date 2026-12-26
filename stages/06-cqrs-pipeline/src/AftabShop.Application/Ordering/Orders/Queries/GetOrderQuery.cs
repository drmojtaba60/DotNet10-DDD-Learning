using AftabShop.Application.Common;
using AftabShop.Application.Cqrs;
using AftabShop.Application.Ordering.ReadModels;

namespace AftabShop.Application.Ordering.Orders.Queries;

public sealed record GetOrderQuery(Guid OrderId) : IQuery<Result<OrderDetailsView>>;

public sealed record GetCustomerOrdersQuery(Guid CustomerId) : IQuery<Result<IReadOnlyList<OrderSummaryView>>>;

public sealed record ListRecentOrdersQuery(int Take = 20) : IQuery<Result<IReadOnlyList<OrderSummaryView>>>;

/// <summary>
/// هندلر پرس‌وجو: برخلاف مرحله ۰۳، **هیچ Aggregate ای بارگذاری نمی‌شود**.
/// این تفکیک، بزرگ‌ترین سود عملی CQRS است: گزارش‌ها و صفحه‌های فهرست،
/// مدل دامنه و تراکنش‌های نوشتن را کند نمی‌کنند.
/// </summary>
public sealed class GetOrderHandler(IOrderReadModel readModel) : IQueryHandler<GetOrderQuery, Result<OrderDetailsView>>
{
    public async Task<Result<OrderDetailsView>> HandleAsync(GetOrderQuery query, CancellationToken cancellationToken = default)
    {
        var view = await readModel.FindAsync(query.OrderId, cancellationToken);

        return view is null
            ? Result.Failure<OrderDetailsView>(OrderErrors.NotFound(query.OrderId))
            : Result.Success(view);
    }
}

public sealed class GetCustomerOrdersHandler(IOrderReadModel readModel)
    : IQueryHandler<GetCustomerOrdersQuery, Result<IReadOnlyList<OrderSummaryView>>>
{
    public Task<Result<IReadOnlyList<OrderSummaryView>>> HandleAsync(
        GetCustomerOrdersQuery query,
        CancellationToken cancellationToken = default)
        => DomainErrorMapper.TryAsync(async () =>
        {
            var orders = await readModel.ListByCustomerAsync(query.CustomerId, cancellationToken);
            return Result.Success(orders);
        });
}

public sealed class ListRecentOrdersHandler(IOrderReadModel readModel)
    : IQueryHandler<ListRecentOrdersQuery, Result<IReadOnlyList<OrderSummaryView>>>
{
    public Task<Result<IReadOnlyList<OrderSummaryView>>> HandleAsync(
        ListRecentOrdersQuery query,
        CancellationToken cancellationToken = default)
        => DomainErrorMapper.TryAsync(async () =>
        {
            var orders = await readModel.ListRecentAsync(Math.Clamp(query.Take, 1, 100), cancellationToken);
            return Result.Success(orders);
        });
}
