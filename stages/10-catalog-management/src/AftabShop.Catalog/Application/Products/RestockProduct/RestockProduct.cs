using AftabShop.Application.Common;
using AftabShop.Application.Cqrs;
using AftabShop.Catalog.Domain;

namespace AftabShop.Catalog.Application.Products.RestockProduct;

/// <summary>شارژ انبار: عملیات مدیریتی که فقط از مسیر رفتار Aggregate انجام می‌شود.</summary>
public sealed record RestockProductCommand(Guid ProductId, int Quantity) : ICommand<Result<int>>;

public sealed class RestockProductHandler(
    IProductRepository repository,
    ICatalogUnitOfWork unitOfWork,
    TimeProvider clock) : ICommandHandler<RestockProductCommand, Result<int>>
{
    public Task<Result<int>> HandleAsync(RestockProductCommand command, CancellationToken cancellationToken = default)
        => DomainErrorMapper.TryAsync(async () =>
        {
            var product = await repository.FindAsync(ProductId.From(command.ProductId), cancellationToken);

            if (product is null)
                return Result.Failure<int>(ProductErrors.NotFound(command.ProductId));

            product.Restock(command.Quantity, clock.GetUtcNow());

            await unitOfWork.SaveChangesAsync(cancellationToken);

            // خروجی، موجودی جدید است: مدیر باید نتیجه‌ی کارش را ببیند
            return Result.Success(product.AvailableStock);
        });
}
