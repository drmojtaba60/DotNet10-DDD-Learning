# ---------- مرحله ۱: ساخت (Build) ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# ابتدا فقط فایل‌های پروژه را کپی می‌کنیم تا لایه‌ی Restore در کش بماند
COPY global.json Directory.Build.props AftabShop.slnx ./
COPY src/AftabShop.SharedKernel/*.csproj src/AftabShop.SharedKernel/
COPY src/AftabShop.Domain/*.csproj src/AftabShop.Domain/
COPY src/AftabShop.Application/*.csproj src/AftabShop.Application/
COPY src/AftabShop.Infrastructure/*.csproj src/AftabShop.Infrastructure/
COPY src/AftabShop.Catalog/*.csproj src/AftabShop.Catalog/
COPY src/AftabShop.Integration/*.csproj src/AftabShop.Integration/
COPY src/AftabShop.Api/*.csproj src/AftabShop.Api/
RUN dotnet restore src/AftabShop.Api/AftabShop.Api.csproj

# سپس کد را کپی و منتشر می‌کنیم
COPY src/ src/
RUN dotnet publish src/AftabShop.Api/AftabShop.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

# ---------- مرحله ۲: اجرا (Runtime) ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_URLS=http://+:8080 \
    ConnectionStrings__AftabShop="Data Source=/data/aftabshop.db" \
    ConnectionStrings__AftabCatalog="Data Source=/data/aftabshop-catalog.db"

# کاربر غیر root (تصویر رسمی aspnet، کاربر app را دارد)
RUN mkdir -p /data && chown -R app:app /data
USER app

COPY --from=build /app/publish .

VOLUME ["/data"]
EXPOSE 8080

HEALTHCHECK --interval=30s --timeout=3s --start-period=15s --retries=3 \
    CMD ["/bin/sh", "-c", "curl -fsS http://localhost:8080/health || exit 1"]

ENTRYPOINT ["dotnet", "AftabShop.Api.dll"]
