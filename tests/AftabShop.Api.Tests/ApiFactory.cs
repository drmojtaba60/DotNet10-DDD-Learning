using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace AftabShop.Api.Tests;

/// <summary>
/// کارخانه‌ی تست یکپارچه: برنامه‌ی واقعی را در حافظه اجرا می‌کند (بدون پورت شبکه)
/// و پایگاه‌داده‌ها را به فایل‌های موقت هدایت می‌کند تا تست‌ها روی داده‌ی واقعی و ایزوله اجرا شوند.
///
/// چرا فایل موقت و نه InMemory provider؟ چون InMemory، محدودیت‌ها و رفتار SQLite را شبیه‌سازی نمی‌کند؛
/// تست یکپارچه‌ای که روی دیتابیس واقعی اجرا نشود، اعتماد کاذب می‌دهد.
/// </summary>
public sealed class ApiFactory : WebApplicationFactory<Program>
{
    /// <summary>کلید امضای ثابت تست‌ها (فقط برای تست؛ هرگز در تولید استفاده نمی‌شود).</summary>
    public const string TestSigningKey = "aftabshop-api-tests-signing-key-32bytes!";

    /// <summary>کلید پایانه‌ی توکن توسعه در تست‌ها.</summary>
    public const string TestDevApiKey = "test-dev-key";

    /// <summary>
    /// نکته‌ی مهم (مرحله ۱۰): <c>Program</c> تنظیمات احراز هویت را در همان لحظه‌ی راه‌اندازی می‌خواند،
    /// پیش از آن‌که <c>ConfigureAppConfiguration</c> این کارخانه اعمال شود. بنابراین این مقادیر
    /// هم به‌صورت متغیر محیطی (که بالاترین اولویت را دارد) تنظیم می‌شوند:
    /// <c>Auth__SigningKey</c> و <c>Auth__DevApiKey</c>.
    /// این همان روشی است که در استقرار واقعی هم استفاده می‌شود — نه کلید در فایل.
    /// </summary>
    static ApiFactory()
    {
        Environment.SetEnvironmentVariable("Auth__SigningKey", TestSigningKey);
        Environment.SetEnvironmentVariable("Auth__DevApiKey", TestDevApiKey);
        Environment.SetEnvironmentVariable("Auth__Issuer", "AftabShop");
        Environment.SetEnvironmentVariable("Auth__Audience", "AftabShopClients");
    }

    private readonly string _orderingDatabase = Path.Combine(Path.GetTempPath(), $"aftab-order-{Guid.NewGuid():N}.db");
    private readonly string _catalogDatabase = Path.Combine(Path.GetTempPath(), $"aftab-catalog-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:AftabShop"] = $"Data Source={_orderingDatabase}",
                ["ConnectionStrings:AftabCatalog"] = $"Data Source={_catalogDatabase}",
                ["Pricing:DiscountPercent"] = "10",
                ["Auth:Issuer"] = "AftabShop",
                ["Auth:Audience"] = "AftabShopClients",
                ["Auth:SigningKey"] = TestSigningKey,
                ["Auth:DevApiKey"] = TestDevApiKey,
                ["Auth:ExpiryMinutes"] = "60",
            });
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (!disposing)
            return;

        foreach (var path in new[] { _orderingDatabase, _catalogDatabase })
        {
            try
            {
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch (IOException)
            {
                // فایل ممکن است هنوز توسط SQLite نگه داشته شده باشد؛ در تست اهمیتی ندارد.
            }
        }
    }
}
