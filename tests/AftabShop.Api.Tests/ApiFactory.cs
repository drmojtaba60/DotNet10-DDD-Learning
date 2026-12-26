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
