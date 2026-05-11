using Microsoft.EntityFrameworkCore;
using PersonalAccount.Common.Core;
using PersonalAccount.Common.Models;
using PersonalAccount.Data;
using PersonalAccount.Data.Logics;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// ── Подключение слоя данных ──────────────────────────────────────────────────
var apiOptions = builder.Configuration
    .GetSection(nameof(ApiOptions))
    .Get<ApiOptions>()
    ?? throw new InvalidOperationException(
        $"Отсутствует секция {nameof(ApiOptions)} в appsettings.json");

builder.Services.AddSingleton(apiOptions);

builder.Services.AddDbContext<PersonalAccountContext>(options =>
    options.UseNpgsql(apiOptions.ConnectionString));

// Регистрируем как Scoped (не Singleton), чтобы не было конфликта
// с жизненным циклом DbContext
builder.Services.AddScoped<ICompanySettingsRepository, CompanySettingsRepository>();
// ────────────────────────────────────────────────────────────────────────────

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
