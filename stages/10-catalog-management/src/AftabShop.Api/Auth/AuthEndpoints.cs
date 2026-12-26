using AftabShop.Api.Endpoints;
using Microsoft.Extensions.Options;

namespace AftabShop.Api.Auth;

/// <summary>بدنه‌ی درخواست صدور توکن توسعه.</summary>
public sealed record DevTokenRequest(string Username, string Role = "Admin");

/// <summary>
/// پایانه‌ی «صدور توکن توسعه» — فقط در Development ثبت می‌شود.
///
/// چرا وجود دارد؟ برای این‌که دوره و تست‌ها بدون یک سرور هویت واقعی اجرا شوند.
/// چرا خطرناک است؟ چون هر کسی با کلید توسعه می‌تواند توکن Admin بگیرد.
/// در تولید: این فایل حذف می‌شود و توکن از IdP واقعی می‌آید.
/// </summary>
public sealed class AuthEndpoints : IEndpoint
{
    private static readonly string[] AllowedRoles = ["Admin", "Customer"];

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/dev-token", (
                DevTokenRequest request,
                HttpContext httpContext,
                JwtTokenService tokenService,
                IOptions<JwtOptions> options) =>
            {
                var configuredKey = options.Value.DevApiKey;

                if (string.IsNullOrWhiteSpace(configuredKey) ||
                    !httpContext.Request.Headers.TryGetValue("X-Dev-Key", out var providedKey) ||
                    !string.Equals(providedKey, configuredKey, StringComparison.Ordinal))
                {
                    return Results.Problem(
                        title: "دسترسی مجاز نیست",
                        detail: "کلید توسعه (هدر X-Dev-Key) نامعتبر است.",
                        statusCode: StatusCodes.Status401Unauthorized,
                        extensions: new Dictionary<string, object?> { ["code"] = "auth.dev_key_invalid" });
                }

                if (!AllowedRoles.Contains(request.Role, StringComparer.OrdinalIgnoreCase))
                {
                    return Results.Problem(
                        title: "نقش نامعتبر است",
                        detail: $"نقش باید یکی از {string.Join(" یا ", AllowedRoles)} باشد.",
                        statusCode: StatusCodes.Status400BadRequest,
                        extensions: new Dictionary<string, object?> { ["code"] = "auth.role_invalid" });
                }

                var (token, expiresAt) = tokenService.CreateToken(request.Username, request.Role);

                return Results.Ok(new { accessToken = token, tokenType = "Bearer", expiresAt, role = request.Role });
            })
            .AllowAnonymous()
            .WithTags("احراز هویت")
            .WithName("DevToken")
            .WithSummary("صدور توکن JWT برای توسعه و تست (فقط در محیط Development)");
    }
}
