using AftabShop.Application.Common;
using AftabShop.Domain.Ordering;
using AftabShop.Domain.Ordering.ValueObjects;

namespace AftabShop.Application.Ordering.Orders.Queries;

public sealed record GetOrderQuery(Guid OrderId);

public sealed record GetCustomerOrdersQuery(Guid CustomerId);

/// <summary>
/// سمت «خواندن» (Query). در این مرحله هم از Repository استفاده می‌کند،
/// اما توجه کنید که DTO می‌سازیم و Aggregate را بیرون نمی‌دهیم.
/// در مرحله ۰۶ (CQRS) این کلاس به یک کوئری مستقیم و بهینه روی دیتابیس تبدیل می‌شود
/// تا مسیر خواندن، باری روی مدل دامنه تحمیل نکند.
/// </summary>
public sealed class GetOrderHandler(IOrderRepository repository)
{
    public Task<Result<OrderDto>> HandleAsync(GetOrderQuery query, CancellationToken cancellationToken = default)
        => DomainErrorMapper.TryAsync(async () =>
        {
            var order = await repository.FindAsync(OrderId.From(query.OrderId), cancellationToken);
            return order is null
                ? Result.Failure<OrderDto>(OrderErrors.NotFound(query.OrderId))
                : Result.Success(OrderDto.FromDomain(order));
        });
}

public sealed class GetCustomerOrdersHandler(IOrderRepository repository)
{
    public Task<Result<IReadOnlyList<OrderDto>>> HandleAsync(GetCustomerOrdersQuery query, CancellationToken cancellationToken = default)
        => DomainErrorMapper.TryAsync(async () =>
        {
            var orders = await repository.ListByCustomerAsync(CustomerId.From(query.CustomerId), cancellationToken);
            IReadOnlyList<OrderDto> result = orders.Select(OrderDto.FromDomain).ToList();
            return Result.Success(result);
        });
}
