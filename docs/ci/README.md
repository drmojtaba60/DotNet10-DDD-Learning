# فعال‌سازی CI (GitHub Actions)

فایل آماده‌ی گردش‌کار CI در همین پوشه است: [`github-workflow-ci.yml`](github-workflow-ci.yml)

## چرا این‌جا و نه در `.github/workflows/`؟

GitHub اجازه‌ی ساخت/تغییر فایل‌های `.github/workflows/*` را به توکن‌های OAuth و
برخی توکن‌های دسترسی بدون اسکوپ `workflow` نمی‌دهد. محتوای فایل، کامل و آماده است؛
برای فعال‌کردن CI فقط باید در مسیر درست قرار بگیرد:

### راه ۱ — از رابط وب (۳۰ ثانیه)
1. در GitHub برو به: **Add file → Create new file**
2. نام فایل: `.github/workflows/ci.yml`
3. محتوای `docs/ci/github-workflow-ci.yml` را کپی کن و Commit کن.

### راه ۲ — از خط فرمان (با توکنی که اسکوپ `workflow` دارد)

```bash
mkdir -p .github/workflows
cp docs/ci/github-workflow-ci.yml .github/workflows/ci.yml
git add .github/workflows/ci.yml
git commit -m "CI: فعال‌سازی GitHub Actions"
git push
```

## این گردش‌کار چه می‌کند؟

| گام | کار |
|---|---|
| Restore / Build | `dotnet restore` و بیلد Release با `TreatWarningsAsErrors=true` |
| Test | اجرای ۱۰۵ تست در ۶ پروژه |
| Migration guard | `dotnet ef migrations has-pending-model-changes` برای هر دو DbContext |
| Docker | ساخت تصویر `aftabshop-api` |

> کد کامل و اجراشدنی همین فایل در اسنپ‌شات مرحله ۰۹ هم هست:
> `stages/09-testing-and-delivery/.github/workflows/ci.yml`
