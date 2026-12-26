namespace AftabShop.Api.Endpoints;

/// <summary>
/// قرارداد «پایانه» (Endpoint) برای ثبت خودکار.
/// چرا؟ چون افزودن هر قابلیت جدید نباید Program.cs را تغییر دهد؛ کافی است یک کلاس جدید اضافه شود.
/// (ثبت خودکار در Program.cs با اسکن اسمبلی انجام می‌شود — ۳ خط کد، بدون پکیج اضافه.)
/// </summary>
public interface IEndpoint
{
    void MapEndpoint(IEndpointRouteBuilder app);
}
