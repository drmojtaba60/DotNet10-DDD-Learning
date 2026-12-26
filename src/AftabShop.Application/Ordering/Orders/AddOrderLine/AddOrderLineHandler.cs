using AftabShop.Application.Abstractions;
using AftabShop.Application.Cqrs;
using AftabShop.Application.Common;
using AftabShop.Domain.Ordering;
using AftabShop.Domain.Ordering.Policies;
using AftabShop.Domain.Ordering.Services;
using AftabShop.Domain.Ordering.ValueObjects;

namespace AftabShop.Application.Ordering.Orders.AddOrderLine;

public sealed class AddOrderLineHandler(
    IOrderRepository repository,
    IProductPriceProvider productPriceProvider,
    IDiscountPolicy discountPolicy,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
: ICommandHandler<AddOrderLineCommand, Result<AddOrderLineResult>>
{
    public Task<Result<AddOrderLineResult>> HandleAsync(AddOrderLineCommand command, CancellationToken cancellationToken = default)
        => DomainErrorMapper.TryAsync(async () =>
        {
            var order = await repository.FindAsync(OrderId.From(command.OrderId), cancellationToken);
            if (order is null)
                return Result.Failure<AddOrderLineResult>(OrderErrors.NotFound(command.OrderId));

            var price = await productPriceProvider.FindAsync(command.ProductId, order.Currency, cancellationToken);
            if (price is null)
                return Result.Failure<AddOrderLineResult>(OrderErrors.ProductNotFound(command.ProductId));

            var now = clock.GetUtcNow();

            // ۱) تغییر دامنه از مسیر رفتار خودش
            order.AddLine(
                ProductRef.Create(price.ProductId, price.Sku.Value, price.Name),
                price.UnitPrice,
                Quantity.Create(command.Quantity),
                now);

            // ۲) قیمت‌گذاری مجدد کل سفارش با سیاست فعلی تخفیف (سرویس دامنه)
            var pricing = new OrderPricingService(discountPolicy);
            var quote = pricing.ApplyPricing(order, DateOnly.FromDateTime(now.UtcDateTime), now);

            // ۳) Commit
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(new AddOrderLineResult(
                price.UnitPrice.Amount,
                command.Quantity,
                quote.Subtotal.Amount,
                quote.Discount.Amount,
                quote.PayableTotal.Amount));
        });
}
