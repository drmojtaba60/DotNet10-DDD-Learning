using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using AftabShop.Api.Auth;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace AftabShop.Api.Tests;

/// <summary>
/// تست‌های یکپارچه‌ی «مدیریت محصولات» با احراز هویت JWT.
///
/// چه چیزی را قفل می‌کنند؟
/// ۱) مرز امنیتی: بدون توکن ۴۰۱، با نقش غیرمدیر ۴۰۳، با توکن جعلی/منقضی ۴۰۱.
/// ۲) جریان کامل مدیریت: ثبت → ویرایش → شارژ انبار → خروج از فروش → بازگشت.
/// ۳) شکل خطاها: ProblemDetails با کد ماشین‌خوان (RFC 9457) — همان قرارداد مراحل قبل.
/// </summary>
[Collection(ApiCollection.Name)]
public class ProductAdminApiTests(ApiFactory factory)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    // ---------------- کمک‌کننده‌ها ----------------

    private Task<string> GetTokenAsync(string role = "Admin", string username = "mojtaba")
        => ApiTestAuth.GetTokenAsync(factory, role, username);

    private HttpClient CreateClient(string? token)
    {
        var client = factory.CreateClient();

        if (token is not null)
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        return client;
    }

    private static object NewProduct(string sku, decimal price = 120_000m, int stock = 4)
        => new { sku, title = "کتاب مدیریت", priceAmount = price, currencyCode = "IRR", initialStock = stock };

    // ---------------- مرز امنیتی ----------------

    [Fact]
    public async Task ثبت_کالا_بدون_توکن_۴۰۱_می_دهد()
    {
        var client = CreateClient(token: null);

        var response = await client.PostAsJsonAsync("/api/admin/products", NewProduct($"SEC-{Guid.NewGuid():N}"[..12]));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task توکن_با_نقش_مشتری_۴۰۳_می_دهد()
    {
        var client = CreateClient(await GetTokenAsync(role: "Customer", username: "sara"));

        var response = await client.PostAsJsonAsync("/api/admin/products", NewProduct($"SEC-{Guid.NewGuid():N}"[..12]));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task توکن_با_امضای_جعلی_۴۰۱_می_دهد()
    {
        var forged = CreateToken(
            signingKey: "forged-signing-key-that-is-long-enough-32b!",
            expiresAt: DateTime.UtcNow.AddMinutes(30));

        var client = CreateClient(forged);

        var response = await client.PostAsJsonAsync("/api/admin/products", NewProduct($"SEC-{Guid.NewGuid():N}"[..12]));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task توکن_منقضی_۴۰۱_می_دهد()
    {
        var options = factory.Services.GetRequiredService<IOptions<JwtOptions>>().Value;
        var expired = CreateToken(options.SigningKey, DateTime.UtcNow.AddMinutes(-10), notBefore: DateTime.UtcNow.AddHours(-2));

        var client = CreateClient(expired);

        var response = await client.PostAsJsonAsync("/api/admin/products", NewProduct($"SEC-{Guid.NewGuid():N}"[..12]));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task فهرست_عمومی_کالاها_بدون_توکن_کار_می_کند()
    {
        var client = CreateClient(token: null);

        var response = await client.GetAsync("/api/products");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    // ---------------- جریان کامل ----------------

    [Fact]
    public async Task مدیر_می_تواند_کالا_ثبت_ویرایش_شارژ_و_از_فروش_خارج_کند()
    {
        var client = CreateClient(await GetTokenAsync());
        var sku = $"MNG-{Guid.NewGuid():N}"[..12];

        // ۱) ثبت
        var created = await client.PostAsJsonAsync("/api/admin/products", NewProduct(sku, price: 120_000m, stock: 4));
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);

        var productId = (await created.Content.ReadFromJsonAsync<JsonElement>(Json)).GetProperty("productId").GetGuid();
        Assert.Equal($"/api/admin/products/{productId}", created.Headers.Location?.ToString());


        // ۲) خواندن عمومی
        var details = await client.GetFromJsonAsync<JsonElement>($"/api/admin/products/{productId}", Json);
        Assert.Equal(sku.ToUpperInvariant(), details.GetProperty("sku").GetString());   // کد کالا نرمال‌سازی می‌شود
        Assert.Equal(4, details.GetProperty("availableStock").GetInt32());

        // ۳) ویرایش عنوان و قیمت با یک PATCH
        var updated = await client.PatchAsJsonAsync(
            $"/api/admin/products/{productId}",
            new { title = "کتاب مدیریت — ویرایش دوم", priceAmount = 150_000m, currencyCode = "IRR" });
        Assert.Equal(HttpStatusCode.NoContent, updated.StatusCode);

        var afterUpdate = await client.GetFromJsonAsync<JsonElement>($"/api/admin/products/{productId}", Json);
        Assert.Equal("کتاب مدیریت — ویرایش دوم", afterUpdate.GetProperty("title").GetString());
        Assert.Equal(150_000m, afterUpdate.GetProperty("priceAmount").GetDecimal());

        // ۴) شارژ انبار
        var restocked = await client.PostAsJsonAsync($"/api/admin/products/{productId}/restock", new { quantity = 6 });
        Assert.Equal(HttpStatusCode.OK, restocked.StatusCode);
        Assert.Equal(10, (await restocked.Content.ReadFromJsonAsync<JsonElement>(Json)).GetProperty("availableStock").GetInt32());

        // ۵) خروج از فروش: از فهرست عمومی حذف، در فهرست مدیریت می‌ماند
        var deactivated = await client.PostAsync($"/api/admin/products/{productId}/deactivate", content: null);
        Assert.Equal(HttpStatusCode.NoContent, deactivated.StatusCode);

        var publicList = await client.GetFromJsonAsync<JsonElement>("/api/products", Json);
        Assert.DoesNotContain(publicList.EnumerateArray(), row => row.GetProperty("productId").GetGuid() == productId);

        var managed = await client.GetFromJsonAsync<JsonElement>("/api/admin/products", Json);
        Assert.Contains(managed.EnumerateArray(), row => row.GetProperty("productId").GetGuid() == productId);

        // ۶) بازگشت به فروش
        var activated = await client.PostAsync($"/api/admin/products/{productId}/activate", content: null);
        Assert.Equal(HttpStatusCode.NoContent, activated.StatusCode);

        var afterActivate = await client.GetFromJsonAsync<JsonElement>($"/api/admin/products/{productId}", Json);
        Assert.True(afterActivate.GetProperty("isActive").GetBoolean());
    }

    // ---------------- خطاها ----------------

    [Fact]
    public async Task ثبت_کالای_تکراری_۴۰۹_با_کد_خطا_می_دهد()
    {
        var client = CreateClient(await GetTokenAsync());
        var sku = $"DUP-{Guid.NewGuid():N}"[..12];

        Assert.Equal(HttpStatusCode.Created, (await client.PostAsJsonAsync("/api/admin/products", NewProduct(sku))).StatusCode);

        var duplicate = await client.PostAsJsonAsync("/api/admin/products", NewProduct(sku));

        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        var problem = await duplicate.Content.ReadFromJsonAsync<JsonElement>(Json);
        Assert.Equal("product.sku_exists", problem.GetProperty("code").GetString());
    }

    [Fact]
    public async Task ثبت_کالای_نامعتبر_۴۰۰_با_کد_خطا_می_دهد()
    {
        var client = CreateClient(await GetTokenAsync());

        var response = await client.PostAsJsonAsync(
            "/api/admin/products",
            new { sku = "BAD-1", title = "کتاب", priceAmount = -5m, currencyCode = "IRR", initialStock = 1 });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(Json);
        Assert.Equal("product.price_negative", problem.GetProperty("code").GetString());
    }

    [Fact]
    public async Task ویرایش_بدون_هیچ_فیلدی_۴۰۰_می_دهد()
    {
        var client = CreateClient(await GetTokenAsync());
        var created = await client.PostAsJsonAsync("/api/admin/products", NewProduct($"EMP-{Guid.NewGuid():N}"[..12]));
        var productId = (await created.Content.ReadFromJsonAsync<JsonElement>(Json)).GetProperty("productId").GetGuid();

        var response = await client.PatchAsJsonAsync($"/api/admin/products/{productId}", new { title = (string?)null });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(Json);
        Assert.Equal("product.nothing_to_update", problem.GetProperty("code").GetString());
    }

    [Fact]
    public async Task عملیات_روی_کالای_ناموجود_۴۰۴_می‌دهد()
    {
        var client = CreateClient(await GetTokenAsync());
        var missing = Guid.CreateVersion7();

        var notFound = await client.PostAsync($"/api/admin/products/{missing}/deactivate", content: null);

        Assert.Equal(HttpStatusCode.NotFound, notFound.StatusCode);
        var problem = await notFound.Content.ReadFromJsonAsync<JsonElement>(Json);
        Assert.Equal("product.not_found", problem.GetProperty("code").GetString());
    }

    // ---------------- ابزار ساخت توکن ----------------

    /// <summary>ساخت دستی توکن — برای آزمودن حالت‌هایی که پایانه‌ی توکن توسعه به ما نمی‌دهد.</summary>
    private string CreateToken(string signingKey, DateTime expiresAt, DateTime? notBefore = null)
    {
        var options = factory.Services.GetRequiredService<IOptions<JwtOptions>>().Value;

        var token = new JwtSecurityToken(
            issuer: options.Issuer,
            audience: options.Audience,
            claims:
            [
                new Claim(JwtRegisteredClaimNames.Sub, "attacker"),
                new Claim(ClaimTypes.Role, "Admin"),
            ],
            notBefore: notBefore ?? DateTime.UtcNow.AddMinutes(-1),
            expires: expiresAt,
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
                SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
