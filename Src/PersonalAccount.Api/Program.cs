using System.Reflection;
using DbUp;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using PersonalAccount.Api.Logics;
using PersonalAccount.Common.Core;
using PersonalAccount.Data.Extensions;

// Настройки и построитель Web приложения
var builder = WebApplication.CreateBuilder();
var configuration = new ConfigurationBuilder()
                    .AddJsonFile("appsettings.json")
                    .Build();

// Регистрация IOptions
builder.Services.Configure<ApiOptions>(configuration.GetSection(ApiOptions.SectionName));
builder.Services.Configure<ConsoleOptions>(configuration.GetSection(ConsoleOptions.SectionName));

// Получение строки подключения через IOptions
var apiOptions = configuration.GetSection(ApiOptions.SectionName).Get<ApiOptions>()
    ?? throw new InvalidOperationException("ApiOptions not configured");

// Миграции
var upgrader = DeployChanges.To
            .PostgresqlDatabase(apiOptions.PostgreConnection)
            .WithScriptsEmbeddedInAssembly(Assembly.GetAssembly(typeof(PersonalAccount.Data.PersonalAccountDataMarker)))
            .LogToConsole()
            .Build();

var result = upgrader.PerformUpgrade();
if (!result.Successful)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine(result.Error);
    Console.ResetColor();
}

// Подключение сервисов с пробросом IOptions
builder.Services
        .RegistryPersonalAccountData(configuration, apiOptions);

// Регистрация сервисов API
builder.Services.AddScoped<ILoadingService, LoadingService>();

// Настройки Web
builder.Services.AddControllers();
builder.WebHost.UseUrls("http://0.0.0.0:8000");

// Web приложение
var application = builder.Build();
application.UseDeveloperExceptionPage();
application.UseRouting();
application.MapControllers();

// Запуск
application.Run();