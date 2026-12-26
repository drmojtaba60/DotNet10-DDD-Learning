using AftabShop.Application.Common;
using AftabShop.Application.Cqrs;
using AftabShop.Catalog.Domain;

namespace AftabShop.Catalog.Application.Products.ProductActivation;

/// <summary>
/// خروج از فروش و بازگشت به فروش — دو Command جدا، نه یکی با پارامتر bool.
/// چرا؟ چون هر گذار، مجوز و پیامد خودش را دارد (همان درسِ مرحله ۰۳ درباره‌ی وضعیت سفارش).
/// </summary>
public sealed record DeactivateProductCommand(Guid ProductId) : ICommand<Result>;

public sealed record ActivateProductCommand(Guid ProductId) : ICommand<Result>;

public sealed class DeactivateProductHandler(
    IProductRepository repository,
    ICatalogUnitOfWork unitOfWork,
    TimeProvider clock) : ICommandHandler<DeactivateProductCommand, Result>
{
    public Task<Result> HandleAsync(DeactivateProductCommand command, CancellationToken cancellationToken = default)
        => ProductActivation.ExecuteAsync(repository, unitOfWork, command.ProductId,
            product => product.Deactivate(clock.GetUtcNow()), cancellationToken);
}

public sealed class ActivateProductHandler(
    IProductRepository repository,
    ICatalogUnitOfWork unitOfWork) : ICommandHandler<ActivateProductCommand, Result>
{
    public Task<Result> HandleAsync(ActivateProductCommand command, CancellationToken cancellationToken = default)
        => ProductActivation.ExecuteAsync(repository, unitOfWork, command.ProductId,
            product => product.Activate(), cancellationToken);
}

/// <summary>منطق مشترک بارگذاری/اجرا/ذخیره برای گذارهای بی‌پارامتر.</summary>
internal static class ProductActivation
{
    internal static async Task<Result> ExecuteAsync(
        IProductRepository repository,
        ICatalogUnitOfWork unitOfWork,
        Guid productId,
        Action<Product> transition,
        CancellationToken cancellationToken)
    {
        try
        {
            var product = await repository.FindAsync(ProductId.From(productId), cancellationToken);

            if (product is null)
                return Result.Failure(ProductErrors.NotFound(productId));

            transition(product);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
        catch (SharedKernel.Exceptions.DomainException exception)
        {
            return Result.Failure(exception.ToError());
        }
    }
}
