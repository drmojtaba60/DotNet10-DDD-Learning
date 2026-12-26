namespace AftabShop.Application.Cqrs;

/// <summary>قرارداد پایه‌ی هندلر یک درخواست.</summary>
public interface IRequestHandler<in TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    Task<TResponse> HandleAsync(TRequest request, CancellationToken cancellationToken = default);
}

/// <summary>هندلر فرمان؛ از هندلر پرس‌وجو جدا است تا «مرز CQRS» در نوع‌ها دیده شود.</summary>
public interface ICommandHandler<in TCommand, TResponse> : IRequestHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>;

/// <summary>هندلر پرس‌وجو.</summary>
public interface IQueryHandler<in TQuery, TResponse> : IRequestHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>;
