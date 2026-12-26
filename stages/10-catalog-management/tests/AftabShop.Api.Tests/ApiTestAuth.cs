using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace AftabShop.Api.Tests;

/// <summary>
/// ابزار مشترک تست‌ها برای گرفتن توکن و ساختن کارخواه دارای نقش.
///
/// نکته‌ی آموزشی: تست هم مثل کلاینت واقعی باید از مسیر رسمی (پایانه‌ی توکن) عبور کند؛
/// ساختن هویت تقلبی داخل تست، مرز امنیتی را آزمون نمی‌کند.
/// </summary>
internal static class ApiTestAuth
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public static async Task<string> GetTokenAsync(
        ApiFactory factory,
        string role = "Admin",
        string username = "mojtaba")
    {
        using var client = factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/auth/dev-token")
        {
            Content = JsonContent.Create(new { username, role }),
        };
        request.Headers.Add("X-Dev-Key", ApiFactory.TestDevApiKey);

        using var response = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return document.RootElement.GetProperty("accessToken").GetString()!;
    }

    public static async Task<HttpClient> CreateAdminClientAsync(ApiFactory factory)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", await GetTokenAsync(factory));

        return client;
    }
}
