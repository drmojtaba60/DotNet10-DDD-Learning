using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xunit;

namespace AftabShop.Api.Tests;

/// <summary>
/// تست‌های یکپارچه‌ی API: از HTTP تا دیتابیس و برگشت.
/// این تست‌ها «قرارداد سیستم» را قفل می‌کنند: کدهای وضعیت، شکل ProblemDetails و جریان کامل سفارش.
/// </summary>
[Collection(ApiCollection.Name)]
public class OrderApiTests(ApiFactory factory)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    private static int _skuSequence = 8000;

    private static readonly Guid SampleProduct = Guid.Parse("11111111-1111-1111-1111-111111111111");

    private static readonly object ValidAddress = new
    {
        province = "تهران",
        city = "تهران",
        street = "خیابان ولیعصر، پلاک ۱۲",
        postalCode = "1234567890",
        receiverName = "سمیرا رضایی",
        phoneNumber = "09121234567",
    };

    [Fact]
    public async Task سرویس_سلامت_پاسخ_می_دهد()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task جریان_کامل_سفارش_از_ساخت_تا_تحویل_کار_می_کند()
    {
        var client = factory.CreateClient();
        var orderId = await CreateOrderAsync(client);

        var addLine = await client.PostAsJsonAsync($"/api/orders/{orderId}/lines", new { productId = SampleProduct, quantity = 2 });
        Assert.Equal(HttpStatusCode.OK, addLine.StatusCode);

        var placed = await client.PostAsJsonAsync($"/api/orders/{orderId}/place", ValidAddress);
        Assert.Equal(HttpStatusCode.OK, placed.StatusCode);

        var placedBody = await placed.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Placed", placedBody.GetProperty("status").GetString());
        Assert.True(placedBody.GetProperty("payableTotal").GetDecimal() > 0);

        Assert.Equal(HttpStatusCode.NoContent, (await client.PostAsync($"/api/orders/{orderId}/confirm", null)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await client.PostAsync($"/api/orders/{orderId}/ship", null)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await client.PostAsync($"/api/orders/{orderId}/deliver", null)).StatusCode);

        var details = await client.GetFromJsonAsync<JsonElement>($"/api/orders/{orderId}");
        Assert.Equal("Delivered", details.GetProperty("status").GetString());
        Assert.Equal(2, details.GetProperty("totalItems").GetInt32());
    }

    [Fact]
    public async Task ورودی_نامعتبر_پاسخ_400_با_کد_خطا_می_دهد()
    {
        var client = factory.CreateClient();
        var orderId = await CreateOrderAsync(client);

        var response = await client.PostAsJsonAsync($"/api/orders/{orderId}/lines", new { productId = SampleProduct, quantity = 0 });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("quantity.range", problem.GetProperty("code").GetString());
    }

    [Fact]
    public async Task سفارش_ناموجود_پاسخ_404_می_دهد()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync($"/api/orders/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task نقض_قانون_دامنه_پاسخ_409_با_کد_دامنه_می_دهد()
    {
        var client = factory.CreateClient();
        var orderId = await CreateOrderAsync(client);
        await client.PostAsJsonAsync($"/api/orders/{orderId}/lines", new { productId = SampleProduct, quantity = 1 });
        await client.PostAsJsonAsync($"/api/orders/{orderId}/place", ValidAddress);

        var response = await client.PostAsJsonAsync($"/api/orders/{orderId}/lines", new { productId = SampleProduct, quantity = 1 });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.StartsWith("order.status.placed", problem.GetProperty("code").GetString());
    }

    [Fact]
    public async Task قیمت_از_کاتالوگ_خوانده_می_شود_و_موجودی_پس_از_ثبت_سفارش_کم_می_شود()
    {
        var client = factory.CreateClient();
        var admin = await ApiTestAuth.CreateAdminClientAsync(factory);

        // کالای اختصاصی همین تست (مرحله ۱۰): هیچ تست دیگری موجودی آن را مصرف نمی‌کند،
        // پس نتیجه به ترتیب اجرا وابسته نیست — همان درسِ «تست ایزوله».
        // قالب کد کالا در دامنه‌ی سفارش سخت‌گیرانه است (ABK-####)؛ ACL همین‌جا تفاوت دو BC را لو می‌دهد.
        var sku = $"ABK-{Interlocked.Increment(ref _skuSequence)}";
        var created = await admin.PostAsJsonAsync("/api/admin/products", new
        {
            sku,
            title = "کتاب تست موجودی",
            // قیمت باید بالای حداقل مبلغ سفارش باشد (قاعده‌ی مرحله ۰۲)؛ پس مثل کالای نمونه‌ی دوره است.
            priceAmount = 450_000m,
            currencyCode = "IRR",
            initialStock = 10,
        });
        Assert.True(created.StatusCode == HttpStatusCode.Created,
            $"ثبت کالا ({sku}) شکست خورد: {(int)created.StatusCode} — {await created.Content.ReadAsStringAsync()}");

        var productId = (await created.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("productId").GetGuid();
        Assert.Equal(10, await GetStockAsync(client, productId));

        var orderId = await CreateOrderAsync(client);
        var addLine = await client.PostAsJsonAsync($"/api/orders/{orderId}/lines", new { productId, quantity = 2 });
        Assert.True(addLine.IsSuccessStatusCode,
            $"افزودن قلم سفارش شکست خورد: {(int)addLine.StatusCode} — {await addLine.Content.ReadAsStringAsync()}");
        var place = await client.PostAsJsonAsync($"/api/orders/{orderId}/place", ValidAddress);
        Assert.True(place.IsSuccessStatusCode,
            $"ثبت سفارش شکست خورد: {(int)place.StatusCode} — {await place.Content.ReadAsStringAsync()}");

        // رزرو موجودی از مسیر «رویداد یکپارچه‌سازی + Outbox» انجام می‌شود؛ پس چند لحظه صبر می‌کنیم.
        var stockAfter = await WaitForStockAsync(client, productId, expected: 8);

        Assert.Equal(8, stockAfter);
    }

    private static async Task<Guid> CreateOrderAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync(
            "/api/orders",
            new { customerId = Guid.NewGuid(), currencyCode = "IRR" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return body.GetProperty("orderId").GetGuid();
    }

    private static async Task<int> GetStockAsync(HttpClient client, Guid productId)
    {
        var body = await client.GetFromJsonAsync<JsonElement>($"/api/products/{productId}/stock");
        return body.GetProperty("availableStock").GetInt32();
    }

    private static async Task<int> WaitForStockAsync(HttpClient client, Guid productId, int expected)
    {
        // ۳۰ ثانیه صبر: در CI (که چند پروژه‌ی تست موازی اجرا می‌شوند) پردازشگر Outbox دیرتر می‌رسد.
        for (var attempt = 0; attempt < 60; attempt++)
        {
            var stock = await GetStockAsync(client, productId);
            if (stock == expected)
                return stock;

            await Task.Delay(500);
        }

        return await GetStockAsync(client, productId);
    }
}
