using AftabShop.Application.Abstractions;
using AftabShop.Application.Common;
using AftabShop.Application.Cqrs;
using AftabShop.Domain.Ordering;
using AftabShop.Domain.Ordering.ValueObjects;

namespace AftabShop.Application.Ordering.Orders.Lifecycle;

/// <summary>
/// سه مورد استفاده‌ی کوچک گردش سفارش: تأیید، ارسال، تحویل.
/// چرا سه Command جدا و نه یک Command با پارامتر Status؟
/// چون هر گذار «قاعده‌ی خودش» و «مجوز خودش» را دارد؛ یک Command عمومی، دامنه را به یک
/// «setter وضعیت» تنزل می‌دهد و قواعد را از بین می‌برد (نشانه‌ی مدل آنمیک).
/// </summary>
public sealed record ConfirmOrderCommand(Guid OrderId) : ICommand<Result>;

public sealed record ShipOrderCommand(Guid OrderId) : ICommand<Result>;

public sealed record DeliverOrderCommand(Guid OrderId) : ICommand<Result>;

public sealed class ConfirmOrderHandler(IOrderRepository repository, IUnitOfWork unitOfWork)
    : ICommandHandler<ConfirmOrderCommand, Result>
{
    public Task<Result> HandleAsync(ConfirmOrderCommand command, CancellationToken cancellationToken = default)
        => OrderTransition.ExecuteAsync(repository, unitOfWork, OrderId.From(command.OrderId), static order => order.Confirm(), cancellationToken);
}

public sealed class ShipOrderHandler(IOrderRepository repository, IUnitOfWork unitOfWork)
    : ICommandHandler<ShipOrderCommand, Result>
{
    public Task<Result> HandleAsync(ShipOrderCommand command, CancellationToken cancellationToken = default)
        => OrderTransition.ExecuteAsync(repository, unitOfWork, OrderId.From(command.OrderId), static order => order.Ship(), cancellationToken);
}

public sealed class DeliverOrderHandler(IOrderRepository repository, IUnitOfWork unitOfWork)
    : ICommandHandler<DeliverOrderCommand, Result>
{
    public Task<Result> HandleAsync(DeliverOrderCommand command, CancellationToken cancellationToken = default)
        => OrderTransition.ExecuteAsync(repository, unitOfWork, OrderId.From(command.OrderId), static order => order.Deliver(), cancellationToken);
}

/// <summary>منطق مشترک بارگذاری/اجرا/ذخیره برای گذارهای بی‌پارامتر.</summary>
internal static class OrderTransition
{
    internal static async Task<Result> ExecuteAsync(
        IOrderRepository repository,
        IUnitOfWork unitOfWork,
        OrderId orderId,
        Action<Order> transition,
        CancellationToken cancellationToken)
    {
        try
        {
            var order = await repository.FindAsync(orderId, cancellationToken);
            if (order is null)
                return Result.Failure(OrderErrors.NotFound(orderId.Value));

            transition(order);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (SharedKernel.Exceptions.DomainException exception)
        {
            return Result.Failure(exception.ToError());
        }
    }
}
