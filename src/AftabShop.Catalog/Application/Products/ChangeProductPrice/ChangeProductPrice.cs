using AftabShop.Application.Common;
using AftabShop.Application.Cqrs;
using AftabShop.Catalog.Domain;

namespace AftabShop.Catalog.Application.Products.ChangeProductPrice;

public sealed record ChangeProductPriceCommand(Guid ProductId, decimal Amount, string CurrencyCode) : ICommand<Result>;

public sealed class ChangeProductPriceHandler(
    IProductRepository repository,
    ICatalogUnitOfWork unitOfWork,
    TimeProvider clock) : ICommandHandler<ChangeProductPriceCommand, Result>
{
    public Task<Result> HandleAsync(ChangeProductPriceCommand command, CancellationToken cancellationToken = default)
        => DomainErrorMapper.TryAsync(async () =>
        {
            var product = await repository.FindAsync(ProductId.From(command.ProductId), cancellationToken);

            if (product is null)
                return Result.Failure(ProductErrors.NotFound(command.ProductId));

            // قیمت جدید یک شیء ارزشی است؛ اعتبارسنجی واحد پول و دقت اعشار همان‌جا انجام می‌شود
            product.ChangePrice(CatalogPrice.Create(command.Amount, command.CurrencyCode), clock.GetUtcNow());

            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        });
}
