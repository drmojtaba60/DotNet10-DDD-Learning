using AftabShop.Application.Common;
using AftabShop.Application.Cqrs;
using AftabShop.Catalog.Domain;

namespace AftabShop.Catalog.Application.Products.ChangeProductTitle;

public sealed record ChangeProductTitleCommand(Guid ProductId, string Title) : ICommand<Result>;

public sealed class ChangeProductTitleHandler(
    IProductRepository repository,
    ICatalogUnitOfWork unitOfWork) : ICommandHandler<ChangeProductTitleCommand, Result>
{
    public Task<Result> HandleAsync(ChangeProductTitleCommand command, CancellationToken cancellationToken = default)
        => DomainErrorMapper.TryAsync(async () =>
        {
            var product = await repository.FindAsync(ProductId.From(command.ProductId), cancellationToken);

            if (product is null)
                return Result.Failure(ProductErrors.NotFound(command.ProductId));

            product.ChangeTitle(command.Title);   // تغییر بی‌اثر، ذخیره‌ی بی‌دلیل تولید نمی‌کند

            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        });
}
