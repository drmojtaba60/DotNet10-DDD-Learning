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
///
/// نکته‌ی مهم مرحله ۱۰ (که در عمل وقت زیادی گرفت): <c>Program</c> تنظیمات را در همان
/// لحظه‌ی راه‌اندازی می‌خواند، ولی <c>ConfigureAppConfiguration</c> این کارخانه پس از آن اجرا می‌شود.
/// پس هر تنظیمی که <b>پیش از</b> <c>builder.Build()</c> خوانده شود باید از راه
/// <b>متغیر محیطی</b> برسد (مثل <c>ConnectionStrings__AftabCatalog</c> و <c>Auth__SigningKey</c>) —
/// همان روشی که در استقرار واقعی هم به کار می‌رود.
/// </summary>
public sealed class ApiFactory : WebApplicationFactory<Program>
{
    /// <summary>کلید امضای ثابت تست‌ها (فقط برای تست؛ هرگز در تولید استفاده نمی‌شود).</summary>
    public const string TestSigningKey = "aftabshop-api-tests-signing-key-32bytes!";

    /// <summary>کلید پایانه‌ی توکن توسعه در تست‌ها.</summary>
    public const string TestDevApiKey = "test-dev-key";

    // یک جفت پایگاه‌داده‌ی موقت برای کل پروسه‌ی تست (هر اجرا، فایل تازه).
    private static readonly string OrderingDatabase = Path.Combine(Path.GetTempPath(), $"aftab-order-{Guid.NewGuid():N}.db");
    private static readonly string CatalogDatabase = Path.Combine(Path.GetTempPath(), $"aftab-catalog-{Guid.NewGuid():N}.db");

    static ApiFactory()
    {
        Environment.SetEnvironmentVariable("ConnectionStrings__AftabShop", $"Data Source={OrderingDatabase}");
        Environment.SetEnvironmentVariable("ConnectionStrings__AftabCatalog", $"Data Source={CatalogDatabase}");
        Environment.SetEnvironmentVariable("Auth__Issuer", "AftabShop");
        Environment.SetEnvironmentVariable("Auth__Audience", "AftabShopClients");
        Environment.SetEnvironmentVariable("Auth__SigningKey", TestSigningKey);
        Environment.SetEnvironmentVariable("Auth__DevApiKey", TestDevApiKey);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Pricing:DiscountPercent"] = "10",
            });
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (!disposing)
            return;

        Delete(OrderingDatabase);
        Delete(CatalogDatabase);

        static void Delete(string path)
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

/// <summary>
/// همه‌ی تست‌های API یک مجموعه‌ی واحدند: یک کارخانه، یک جفت دیتابیس، اجرای ترتیبی.
/// چرا؟ چون متغیر محیطی (کلید امضا و مسیر دیتابیس) در سطح پروسه است؛ دو کارخانه‌ی موازی
/// با یک متغیر محیطی، همان دیتابیس را قرض می‌گیرند و تست‌ها به هم اثر می‌گذارند.
/// </summary>
[CollectionDefinition(Name)]
public sealed class ApiCollection : ICollectionFixture<ApiFactory>
{
    public const string Name = "AftabShop API";
}
