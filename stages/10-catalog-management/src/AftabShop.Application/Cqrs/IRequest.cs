namespace AftabShop.Application.Cqrs;

/// <summary>
/// ریشه‌ی قرارداد «درخواست» (Request): هر ورودی یک مورد استفاده.
/// این نوع فقط یک «نشانگر» (Marker) است؛ هیچ رفتاری ندارد و هیچ پکیجی لازم نیست.
/// </summary>
public interface IRequest<TResponse>;

/// <summary>
/// «فرمان» (Command): قصدِ تغییر وضعیت. نام‌ها امری‌اند: CreateOrder, PlaceOrder.
/// قاعده‌ی CQRS: Command هیچ‌گاه داده‌ی نمایشی برنمی‌گرداند؛ فقط شناسه/وضعیت نتیجه را می‌دهد.
/// </summary>
public interface ICommand<TResponse> : IRequest<TResponse>;

/// <summary>
/// «پرس‌وجو» (Query): فقط خواندن، بدون هیچ تغییر. نام‌ها پرسشی‌اند: GetOrder, ListRecentOrders.
/// </summary>
public interface IQuery<TResponse> : IRequest<TResponse>;
