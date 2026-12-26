using AftabShop.Application.Common;
using AftabShop.Application.Cqrs;
using AftabShop.Catalog.Domain;
using AftabShop.SharedKernel.Exceptions;

namespace AftabShop.Catalog.Application.Products.RegisterProduct;

/// <summary>ثبت کالای جدید — اولین نوشتن در ماژول کاتالوگ.</summary>
public sealed record RegisterProductCommand(
    string Sku,
    string Title,
    decimal PriceAmount,
    string CurrencyCode,
    int InitialStock) : ICommand<Result<Guid>>;

public sealed class RegisterProductHandler(
    IProductRepository repository,
    ICatalogUnitOfWork unitOfWork,
    TimeProvider clock) : ICommandHandler<RegisterProductCommand, Result<Guid>>
{
    public Task<Result<Guid>> HandleAsync(RegisterProductCommand command, CancellationToken cancellationToken = default)
        => DomainErrorMapper.TryAsync(async () =>
        {
            var price = CatalogPrice.Create(command.PriceAmount, command.CurrencyCode);
            var sku = command.Sku.Trim().ToUpperInvariant();

            // قاعده‌ی یکتایی: بخشی از دامنه است، ولی «چگونه بررسی شود» کار مخزن است
            if (await repository.ExistsBySkuAsync(sku, cancellationToken))
                return Result.Failure<Guid>(ProductErrors.DuplicateSku(sku));

            var product = Product.Register(sku, command.Title, price, command.InitialStock, clock.GetUtcNow());

            await repository.AddAsync(product, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(product.Id.Value);
        });
}
